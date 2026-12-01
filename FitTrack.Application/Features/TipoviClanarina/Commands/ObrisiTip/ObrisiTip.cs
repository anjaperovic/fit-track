using MediatR;

namespace FitTrack.Application.Features.TipoviClanarina.Commands.ObrisiTip;

public record ObrisiTipCommand(int Id) : IRequest;
