using FitTrack.Application.Features.Casovi.Commands.AzurirajCas;
using FitTrack.Application.Features.Casovi.Commands.KreirajCas;
using FitTrack.Application.Features.Casovi.Commands.OtkaziCas;
using FitTrack.Application.Features.Casovi.Queries.GetCasById;
using FitTrack.Application.Features.Casovi.Queries.GetRaspored;
using FitTrack.Application.Features.Casovi.Queries.GetSviCasovi;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FitTrack.API.Controllers;

[ApiController]
[Route("casovi")]
public class CasoviController : ControllerBase
{
    private readonly IMediator _mediator;

    public CasoviController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetRaspored() => Ok(await _mediator.Send(new GetRasporedQuery()));

    [HttpGet("svi")]
    [Authorize(Roles = "Administrator")]
    public async Task<IActionResult> GetSvi() => Ok(await _mediator.Send(new GetSviCasoviQuery()));

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(int id) => Ok(await _mediator.Send(new GetCasByIdQuery(id)));

    [HttpPost]
    [Authorize(Roles = "Administrator")]
    public async Task<IActionResult> Create(KreirajCasCommand command)
    {
        var cas = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id = cas.Id }, cas);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Administrator")]
    public async Task<IActionResult> Update(int id, [FromBody] AzurirajCasCommand command)
    {
        if (id != command.Id) return BadRequest(new { poruka = "ID iz rute i tela zahteva se ne poklapaju." });
        await _mediator.Send(command);
        return NoContent();
    }

    [HttpPost("{id:int}/otkazi")]
    [Authorize(Roles = "Administrator")]
    public async Task<IActionResult> Otkazi(int id)
    {
        await _mediator.Send(new OtkaziCasCommand(id));
        return NoContent();
    }
}
