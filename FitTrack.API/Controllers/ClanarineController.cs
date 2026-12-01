using System.Security.Claims;
using FitTrack.API.Handlers;
using FitTrack.Application.Features.Clanarine.Commands.KupiClanarinu;
using FitTrack.Application.Features.Clanarine.Commands.PromeniAutoObnavljanje;
using FitTrack.Application.Features.Clanarine.Queries.GetMojeClanarine;
using FitTrack.Application.Features.Clanarine.Commands.OtkaziClanarinu;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FitTrack.API.Controllers;

public record KupiClanarinuRequest(int TipClanarineId, bool AutoObnavljanje);
public record PromeniAutoObnavljanjeRequest(bool AutoObnavljanje);

[ApiController]
[Route("clanarine")]
public class ClanarineController : ControllerBase
{
    private readonly IMediator _mediator;

    public ClanarineController(IMediator mediator) => _mediator = mediator;

    private string KorisnikId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    [HttpGet("moje")]
    [Authorize(Roles = "Clan")]
    public async Task<IActionResult> GetMoje() =>
        Ok(await _mediator.Send(new GetMojeClanarineQuery(KorisnikId)));

    [HttpGet("sve")]
    [Authorize(Roles = "Administrator")]
    public async Task<IActionResult> GetSve() =>
        Ok(await _mediator.Send(new GetSveClanarineQuery()));

    [HttpPost]
    [Authorize(Roles = "Clan")]
    public async Task<IActionResult> Kupi(KupiClanarinuRequest request)
    {
        var clanarina = await _mediator.Send(
            new KupiClanarinuCommand(KorisnikId, request.TipClanarineId, request.AutoObnavljanje));
        return CreatedAtAction(nameof(GetMoje), clanarina);
    }

    [HttpPatch("{id:int}/auto-obnavljanje")]
    [Authorize(Roles = "Clan")]
    public async Task<IActionResult> PromeniAutoObnavljanje(int id, PromeniAutoObnavljanjeRequest request)
    {
        await _mediator.Send(new PromeniAutoObnavljanjeCommand(id, KorisnikId, request.AutoObnavljanje));
        return NoContent();
    }

    [HttpPost("{id:int}/otkazi")]
    [Authorize(Roles = "Clan")]
    public async Task<IActionResult> Otkazi(int id)
    {
        await _mediator.Send(new OtkaziClanarinuCommand(id, KorisnikId));
        return NoContent();
    }
}
