using FitTrack.Application.Features.TipoviClanarina.Commands.AzurirajTip;
using FitTrack.Application.Features.TipoviClanarina.Commands.KreirajTip;
using FitTrack.Application.Features.TipoviClanarina.Commands.ObrisiTip;
using FitTrack.Application.Features.TipoviClanarina.Queries.GetSviTipovi;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FitTrack.API.Controllers;

[ApiController]
[Route("tipovi-clanarina")]
public class TipoviClanarinaController : ControllerBase
{
    private readonly IMediator _mediator;

    public TipoviClanarinaController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAll() => Ok(await _mediator.Send(new GetSviTipoviQuery()));

    [HttpPost]
    [Authorize(Roles = "Administrator")]
    public async Task<IActionResult> Create(KreirajTipCommand command)
    {
        var tip = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetAll), new { id = tip.Id }, tip);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Administrator")]
    public async Task<IActionResult> Update(int id, [FromBody] AzurirajTipCommand command)
    {
        if (id != command.Id) return BadRequest(new { poruka = "ID iz rute i tela zahteva se ne poklapaju." });
        await _mediator.Send(command);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Administrator")]
    public async Task<IActionResult> Delete(int id)
    {
        await _mediator.Send(new ObrisiTipCommand(id));
        return NoContent();
    }
}
