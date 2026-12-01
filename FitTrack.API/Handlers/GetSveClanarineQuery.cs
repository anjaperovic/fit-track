using FitTrack.Application.Common.Dtos;
using MediatR;

namespace FitTrack.API.Handlers;

public record GetSveClanarineQuery : IRequest<List<AdminClanarinaDto>>;
