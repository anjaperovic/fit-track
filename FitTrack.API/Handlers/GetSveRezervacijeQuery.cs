using FitTrack.Application.Common.Dtos;
using MediatR;

namespace FitTrack.API.Handlers;


public record GetSveRezervacijeQuery : IRequest<List<AdminRezervacijaDto>>;
