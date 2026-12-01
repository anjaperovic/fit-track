using MediatR;

namespace FitTrack.Application.Features.Casovi.Commands.AzurirajCas;

public record AzurirajCasCommand(
    int Id,
    string Naziv,
    string? Opis,
    int TrenerId,
    DateTime Termin,
    int TrajanjeMinuta,
    int Kapacitet) : IRequest;
