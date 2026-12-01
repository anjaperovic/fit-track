using FitTrack.Application.Common.Dtos;
using MediatR;

namespace FitTrack.Application.Features.Clanarine.Queries.GetMojeClanarine;

public record GetMojeClanarineQuery(string KorisnikId) : IRequest<List<ClanarinaDto>>;
