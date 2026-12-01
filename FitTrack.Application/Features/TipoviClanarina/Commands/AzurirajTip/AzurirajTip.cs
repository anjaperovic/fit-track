using MediatR;

namespace FitTrack.Application.Features.TipoviClanarina.Commands.AzurirajTip;

public record AzurirajTipCommand(int Id, string Naziv, string? Opis, decimal Cena, int TrajanjeDana, int? BrojTermina)
    : IRequest;
