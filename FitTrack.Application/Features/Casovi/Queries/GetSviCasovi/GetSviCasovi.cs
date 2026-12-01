using FitTrack.Application.Common.Dtos;
using MediatR;

namespace FitTrack.Application.Features.Casovi.Queries.GetSviCasovi;

public record GetSviCasoviQuery : IRequest<List<CasDto>>;
