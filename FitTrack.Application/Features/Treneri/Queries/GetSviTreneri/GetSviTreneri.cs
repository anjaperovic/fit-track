using FitTrack.Application.Common.Dtos;
using MediatR;

namespace FitTrack.Application.Features.Treneri.Queries.GetSviTreneri;

public record GetSviTreneriQuery : IRequest<List<TrenerDto>>;
