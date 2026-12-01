using MediatR;

namespace FitTrack.Application.Features.Clanarine.Commands.PromeniAutoObnavljanje;

public record PromeniAutoObnavljanjeCommand(int ClanarinaId, string KorisnikId, bool AutoObnavljanje) : IRequest;
