using FitTrack.Application.Common.Dtos;
using MediatR;

namespace FitTrack.Application.Features.Rezervacije.Queries.GetMojeRezervacije;

public record GetMojeRezervacijeQuery(string KorisnikId) : IRequest<List<RezervacijaDto>>;
