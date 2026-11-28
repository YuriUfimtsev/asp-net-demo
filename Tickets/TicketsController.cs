using System.ComponentModel.DataAnnotations;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace Helpdesk;

[ApiController]
[Route("tickets")]
public sealed class TicketsController(TicketService tickets, IValidator<CreateTicket> validator)
    : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<TicketDto>> Create([FromBody] CreateTicket request, CancellationToken ct)
    {
        var result = await validator.ValidateAsync(request, ct);
        if (!result.IsValid)
        {
            foreach (var error in result.Errors)
                ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
            return ValidationProblem(ModelState);
        }

        var ticket = await tickets.CreateAsync(request.Title!, ct);
        return CreatedAtAction(nameof(Get), new { id = ticket.Id }, ticket);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TicketDto>> Get([FromRoute] int id, CancellationToken ct)
    {
        var ticket = await tickets.FindAsync(id, ct);
        return ticket is null ? NotFound() : Ok(ticket);
    }

    [HttpGet]
    public async Task<ActionResult<List<TicketDto>>> List(
        [FromQuery, Range(1, 50)] int take = 10, CancellationToken ct = default)
    {
        return Ok(await tickets.ListAsync(take, ct));
    }
}
