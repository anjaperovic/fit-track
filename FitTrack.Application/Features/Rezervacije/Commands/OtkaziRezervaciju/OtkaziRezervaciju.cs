using MediatR;

namespace FitTrack.Application.Features.Rezervacije.Commands.OtkaziRezervaciju;

public record OtkaziRezervacijuCommand(int RezervacijaId, string KorisnikId) : IRequest;
