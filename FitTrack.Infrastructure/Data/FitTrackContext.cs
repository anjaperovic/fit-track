using FitTrack.Domain.Entities;
using FitTrack.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FitTrack.Infrastructure.Data;

public class FitTrackContext : IdentityDbContext<Korisnik>
{
    public FitTrackContext(DbContextOptions<FitTrackContext> options) : base(options)
    {
    }

    public DbSet<Trener> Treneri => Set<Trener>();
    public DbSet<TipClanarine> TipoviClanarina => Set<TipClanarine>();
    public DbSet<Clanarina> Clanarine => Set<Clanarina>();
    public DbSet<Cas> Casovi => Set<Cas>();
    public DbSet<Rezervacija> Rezervacije => Set<Rezervacija>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<TipClanarine>(e =>
        {
            e.Property(x => x.Naziv).IsRequired().HasMaxLength(100);
            e.Property(x => x.Cena).HasPrecision(10, 2);
        });

        builder.Entity<Clanarina>(e =>
        {
            e.HasOne(x => x.TipClanarine)
                .WithMany(t => t.Clanarine)
                .HasForeignKey(x => x.TipClanarineId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Trener>(e =>
        {
            e.Property(x => x.Ime).IsRequired().HasMaxLength(100);
            e.Property(x => x.Prezime).IsRequired().HasMaxLength(100);
        });

        builder.Entity<Cas>(e =>
        {
            e.Property(x => x.Naziv).IsRequired().HasMaxLength(150);
            e.HasOne(x => x.Trener)
                .WithMany(t => t.Casovi)
                .HasForeignKey(x => x.TrenerId)
                .OnDelete(DeleteBehavior.Restrict);
            e.Ignore(x => x.BrojZauzetihMesta);
            e.Ignore(x => x.BrojSlobodnihMesta);
        });

        builder.Entity<Rezervacija>(e =>
        {
            e.HasOne(x => x.Cas)
                .WithMany(c => c.Rezervacije)
                .HasForeignKey(x => x.CasId)
                .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(x => x.Clanarina)
                .WithMany(c => c.Rezervacije)
                .HasForeignKey(x => x.ClanarinaId)
                .OnDelete(DeleteBehavior.Restrict);
        });
        
    }
}
