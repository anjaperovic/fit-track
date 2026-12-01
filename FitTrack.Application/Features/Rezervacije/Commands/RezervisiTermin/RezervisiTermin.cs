using FitTrack.Application.Common.Dtos;
using MediatR;

namespace FitTrack.Application.Features.Rezervacije.Commands.RezervisiTermin;

public record RezervisiTerminCommand(int CasId, string KorisnikId) : IRequest<RezervacijaDto>;
