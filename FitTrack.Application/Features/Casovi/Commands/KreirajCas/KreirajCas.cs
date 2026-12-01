using FitTrack.Application.Common.Dtos;
using MediatR;

namespace FitTrack.Application.Features.Casovi.Commands.KreirajCas;

public record KreirajCasCommand(
    string Naziv,
    string? Opis,
    int TrenerId,
    DateTime Termin,
    int TrajanjeMinuta,
    int Kapacitet) : IRequest<CasDto>;
