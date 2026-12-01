using FitTrack.Application.Common.Dtos;
using FitTrack.Application.Common.Exceptions;
using FitTrack.Domain.Repositories;
using MediatR;

namespace FitTrack.Application.Features.Casovi.Queries.GetCasById;

public class GetCasByIdQueryHandler : IRequestHandler<GetCasByIdQuery, CasDto>
{
    private readonly IUnitOfWork _uow;

    public GetCasByIdQueryHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<CasDto> Handle(GetCasByIdQuery request, CancellationToken cancellationToken)
    {
        var cas = await _uow.Casovi.GetByIdWithDetailsAsync(request.Id)
            ?? throw new NotFoundException(nameof(Domain.Entities.Cas), request.Id);

        return new CasDto(
            cas.Id, cas.Naziv, cas.Opis, cas.TrenerId,
            cas.Trener is not null ? $"{cas.Trener.Ime} {cas.Trener.Prezime}" : "",
            cas.Trener?.Specijalnost ?? "",
            cas.Termin, cas.TrajanjeMinuta, cas.Kapacitet, cas.BrojSlobodnihMesta, cas.Status.ToString());
    }
}
