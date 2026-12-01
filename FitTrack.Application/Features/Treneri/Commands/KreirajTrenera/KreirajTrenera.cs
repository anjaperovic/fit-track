using FitTrack.Application.Common.Dtos;
using MediatR;

namespace FitTrack.Application.Features.Treneri.Commands.KreirajTrenera;

public record KreirajTreneraCommand(string Ime, string Prezime, string Specijalnost, string? Biografija)
    : IRequest<TrenerDto>;
