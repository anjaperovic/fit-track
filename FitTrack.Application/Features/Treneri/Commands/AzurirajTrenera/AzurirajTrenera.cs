using MediatR;

namespace FitTrack.Application.Features.Treneri.Commands.AzurirajTrenera;

public record AzurirajTreneraCommand(int Id, string Ime, string Prezime, string Specijalnost, string? Biografija)
    : IRequest;
