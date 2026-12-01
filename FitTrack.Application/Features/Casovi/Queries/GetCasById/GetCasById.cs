using FitTrack.Application.Common.Dtos;
using MediatR;

namespace FitTrack.Application.Features.Casovi.Queries.GetCasById;

public record GetCasByIdQuery(int Id) : IRequest<CasDto>;
