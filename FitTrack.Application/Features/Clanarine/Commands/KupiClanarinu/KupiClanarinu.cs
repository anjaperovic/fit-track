using FitTrack.Application.Common.Dtos;
using MediatR;

namespace FitTrack.Application.Features.Clanarine.Commands.KupiClanarinu;

public record KupiClanarinuCommand(string KorisnikId, int TipClanarineId, bool AutoObnavljanje)
    : IRequest<ClanarinaDto>;
