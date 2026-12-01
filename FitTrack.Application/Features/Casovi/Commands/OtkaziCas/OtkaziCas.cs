using MediatR;

namespace FitTrack.Application.Features.Casovi.Commands.OtkaziCas;

public record OtkaziCasCommand(int CasId) : IRequest;
