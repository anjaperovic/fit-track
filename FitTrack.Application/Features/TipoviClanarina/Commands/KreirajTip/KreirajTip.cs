using FitTrack.Application.Common.Dtos;
using MediatR;

namespace FitTrack.Application.Features.TipoviClanarina.Commands.KreirajTip;

public record KreirajTipCommand(string Naziv, string? Opis, decimal Cena, int TrajanjeDana, int? BrojTermina)
    : IRequest<TipClanarineDto>;
