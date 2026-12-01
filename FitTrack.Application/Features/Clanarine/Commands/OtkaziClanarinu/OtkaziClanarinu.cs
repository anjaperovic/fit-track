using MediatR;

namespace FitTrack.Application.Features.Clanarine.Commands.OtkaziClanarinu;

public record OtkaziClanarinuCommand(int ClanarinaId, string KorisnikId) : IRequest;
