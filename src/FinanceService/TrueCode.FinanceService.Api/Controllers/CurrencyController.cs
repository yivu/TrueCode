using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrueCode.FinanceService.Application.Commands;
using TrueCode.FinanceService.Application.DTOs;
using TrueCode.FinanceService.Application.Queries;

namespace TrueCode.FinanceService.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CurrencyController(IMediator mediator) : ControllerBase
{
    private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? User.FindFirstValue("sub")
        ?? throw new InvalidOperationException("User id claim not found."));

    /// <summary>Returns the authenticated user's favorite currencies with rates.</summary>
    [HttpGet("favorites")]
    public async Task<ActionResult<FavoritesResponse>> GetFavorites(CancellationToken ct)
    {
        var result = await mediator.Send(new GetCurrenciesForUserQuery(CurrentUserId), ct);
        return Ok(result);
    }

    /// <summary>Adds a currency to the authenticated user's favorites.</summary>
    [HttpPost("favorites")]
    public async Task<IActionResult> AddFavorite([FromBody] int currencyId, CancellationToken ct)
    {
        try
        {
            await mediator.Send(new AddFavoriteCommand(CurrentUserId, currencyId), ct);
            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    /// <summary>Removes a currency from the authenticated user's favorites.</summary>
    [HttpDelete("favorites/{currencyId:int}")]
    public async Task<IActionResult> RemoveFavorite(int currencyId, CancellationToken ct)
    {
        try
        {
            await mediator.Send(new RemoveFavoriteCommand(CurrentUserId, currencyId), ct);
            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    /// <summary>Adds multiple currencies to the authenticated user's favorites in one request.</summary>
    [HttpPost("favorites/bulk")]
    public async Task<IActionResult> AddFavoritesBulk([FromBody] IReadOnlyList<int> currencyIds, CancellationToken ct)
    {
        try
        {
            var result = await mediator.Send(new AddFavoritesBulkCommand(CurrentUserId, currencyIds), ct);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>Removes multiple currencies from the authenticated user's favorites in one request.</summary>
    [HttpDelete("favorites/bulk")]
    public async Task<IActionResult> RemoveFavoritesBulk([FromBody] IReadOnlyList<int> currencyIds, CancellationToken ct)
    {
        var result = await mediator.Send(new RemoveFavoritesBulkCommand(CurrentUserId, currencyIds), ct);
        return Ok(result);
    }
}
