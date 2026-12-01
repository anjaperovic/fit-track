using FitTrack.Application.Features.Treneri.Commands.AzurirajTrenera;
using FitTrack.Application.Features.Treneri.Commands.KreirajTrenera;
using FitTrack.Application.Features.Treneri.Commands.ObrisiTrenera;
using FitTrack.Application.Features.Treneri.Queries.GetSviTreneri;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FitTrack.API.Controllers;

[ApiController]
[Route("treneri")]
public class TreneriController : ControllerBase
{
    private readonly IMediator _mediator;

    public TreneriController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAll() => Ok(await _mediator.Send(new GetSviTreneriQuery()));

    [HttpPost]
    [Authorize(Roles = "Administrator")]
    public async Task<IActionResult> Create(KreirajTreneraCommand command)
    {
        var trener = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetAll), new { id = trener.Id }, trener);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Administrator")]
    public async Task<IActionResult> Update(int id, [FromBody] AzurirajTreneraCommand command)
    {
        if (id != command.Id) return BadRequest(new { poruka = "ID iz rute i tela zahteva se ne poklapaju." });
        await _mediator.Send(command);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Administrator")]
    public async Task<IActionResult> Delete(int id)
    {
        await _mediator.Send(new ObrisiTreneraCommand(id));
        return NoContent();
    }
}
