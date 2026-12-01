using System.Security.Claims;
using FitTrack.API.Handlers;
using FitTrack.Application.Features.Rezervacije.Commands.OtkaziRezervaciju;
using FitTrack.Application.Features.Rezervacije.Commands.RezervisiTermin;
using FitTrack.Application.Features.Rezervacije.Queries.GetMojeRezervacije;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FitTrack.API.Controllers;

public record RezervisiTerminRequest(int CasId);

[ApiController]
[Route("rezervacije")]
public class RezervacijeController : ControllerBase
{
    private readonly IMediator _mediator;

    public RezervacijeController(IMediator mediator) => _mediator = mediator;

    private string KorisnikId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    [HttpGet("moje")]
    [Authorize(Roles = "Clan")]
    public async Task<IActionResult> GetMoje() =>
        Ok(await _mediator.Send(new GetMojeRezervacijeQuery(KorisnikId)));

    [HttpGet("sve")]
    [Authorize(Roles = "Administrator")]
    public async Task<IActionResult> GetSve() =>
        Ok(await _mediator.Send(new GetSveRezervacijeQuery()));

    [HttpPost]
    [Authorize(Roles = "Clan")]
    public async Task<IActionResult> Rezervisi(RezervisiTerminRequest request)
    {
        var rezervacija = await _mediator.Send(new RezervisiTerminCommand(request.CasId, KorisnikId));
        return CreatedAtAction(nameof(GetMoje), rezervacija);
    }

    [HttpPost("{id:int}/otkazi")]
    [Authorize(Roles = "Clan")]
    public async Task<IActionResult> Otkazi(int id)
    {
        await _mediator.Send(new OtkaziRezervacijuCommand(id, KorisnikId));
        return NoContent();
    }
}
