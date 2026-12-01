using MediatR;

namespace FitTrack.Application.Features.Treneri.Commands.ObrisiTrenera;

public record ObrisiTreneraCommand(int Id) : IRequest;
