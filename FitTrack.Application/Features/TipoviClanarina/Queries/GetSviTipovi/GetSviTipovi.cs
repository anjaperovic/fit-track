using FitTrack.Application.Common.Dtos;
using MediatR;

namespace FitTrack.Application.Features.TipoviClanarina.Queries.GetSviTipovi;

public record GetSviTipoviQuery : IRequest<List<TipClanarineDto>>;
