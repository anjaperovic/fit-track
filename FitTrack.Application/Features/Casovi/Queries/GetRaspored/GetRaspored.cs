using FitTrack.Application.Common.Dtos;
using MediatR;

namespace FitTrack.Application.Features.Casovi.Queries.GetRaspored;

public record GetRasporedQuery : IRequest<List<CasDto>>;
