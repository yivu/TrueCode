using MediatR;

namespace TrueCode.FinanceService.Application.Commands;

/// <summary>Removes multiple currencies from the user's favorites in one operation.</summary>
public record RemoveFavoritesBulkCommand(int UserId, IReadOnlyList<int> CurrencyIds) : IRequest<RemoveFavoritesBulkResult>;

/// <summary>Reports how many currencies were removed vs not found.</summary>
public record RemoveFavoritesBulkResult(int Removed, int NotFound);
