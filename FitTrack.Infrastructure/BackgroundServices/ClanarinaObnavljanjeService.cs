using FitTrack.Domain.Entities;
using FitTrack.Domain.Enums;
using FitTrack.Domain.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace FitTrack.Infrastructure.BackgroundServices;

public class ClanarinaObnavljanjeService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<ClanarinaObnavljanjeService> _logger;
    private readonly TimeSpan _interval;

    public ClanarinaObnavljanjeService(
        IServiceScopeFactory scopeFactory,
        ILogger<ClanarinaObnavljanjeService> logger,
        IConfiguration configuration)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;

        var minuti = configuration.GetValue<int?>("ClanarinaObnavljanje:IntervalMinuta") ?? 60;
        _interval = TimeSpan.FromMinutes(minuti);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation(
            "ClanarinaObnavljanjeService pokrenut. Provera na svakih {Minuti} minuta.",
            _interval.TotalMinutes);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ObradiIsteklecClanarineAsync(stoppingToken);
                await OznaciIskorisceneRezervacijeAsync(stoppingToken);
                await OznaciOdrzaneCasoveAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                // Greška u jednom prolazu nece da obori  servis -sledeci prolaz  opet pokusava
                _logger.LogError(ex, "Greška prilikom obrade isteklih članarina.");
            }

            await Task.Delay(_interval, stoppingToken);
        }
    }

    private async Task ObradiIsteklecClanarineAsync(CancellationToken ct)
    {
        using var scope = _scopeFactory.CreateScope();
        var uow = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

        var sada = DateTime.UtcNow;
        var istekle = await uow.Clanarine.GetIsteklePreDatumaAsync(sada, StatusClanarine.Aktivna);

        if (istekle.Count == 0)
        {
            return;
        }

        foreach (var clanarina in istekle)
        {
            clanarina.Status = StatusClanarine.Istekla;

            if (clanarina.AutoObnavljanje && clanarina.TipClanarine is not null)
            {
                var tip = clanarina.TipClanarine;
                var nova = new Clanarina
                {
                    KorisnikId = clanarina.KorisnikId,
                    TipClanarineId = tip.Id,
                    DatumPocetka = sada,
                    DatumIsteka = sada.AddDays(tip.TrajanjeDana),
                    BrojPreostalihTermina = tip.BrojTermina,
                    Status = StatusClanarine.Aktivna,
                    AutoObnavljanje = true
                };

                await uow.Clanarine.AddAsync(nova);

                _logger.LogInformation(
                    "Članarina {StaraId} korisnika {KorisnikId} je automatski obnovljena.",
                    clanarina.Id, clanarina.KorisnikId);
            }
            else
            {
                _logger.LogInformation(
                    "Članarina {Id} korisnika {KorisnikId} je istekla.",
                    clanarina.Id, clanarina.KorisnikId);
            }
        }

        await uow.SaveChangesAsync();
    }

    private async Task OznaciIskorisceneRezervacijeAsync(CancellationToken ct)
    {
        using var scope = _scopeFactory.CreateScope();
        var uow = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

        var rezervacije = await uow.Rezervacije.GetZaOznacavanjeIskoriscenihAsync(DateTime.UtcNow);
        if (rezervacije.Count == 0)
        {
            return;
        }

        foreach (var rezervacija in rezervacije)
        {
            rezervacija.Status = StatusRezervacije.Iskorisceno;
        }

        await uow.SaveChangesAsync();

        _logger.LogInformation(
            "{Broj} rezervacija(a) označeno kao iskorišćeno (termin časa je prošao).", rezervacije.Count);
    }

    private async Task OznaciOdrzaneCasoveAsync(CancellationToken ct)
    {
        using var scope = _scopeFactory.CreateScope();
        var uow = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

        var casovi = await uow.Casovi.GetZaOznacavanjeOdrzanihAsync(DateTime.UtcNow);
        if (casovi.Count == 0)
        {
            return;
        }

        foreach (var cas in casovi)
        {
            cas.Status = StatusCasa.Odrzan;
        }

        await uow.SaveChangesAsync();

        _logger.LogInformation("{Broj} čas(ova) označeno kao održano.", casovi.Count);
    }
}
