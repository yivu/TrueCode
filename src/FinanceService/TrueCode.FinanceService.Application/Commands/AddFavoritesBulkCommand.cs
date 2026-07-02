using MediatR;

namespace TrueCode.FinanceService.Application.Commands;

/// <summary>Adds multiple currencies to the user's favorites in one operation.</summary>
public record AddFavoritesBulkCommand(int UserId, IReadOnlyList<int> CurrencyIds) : IRequest<AddFavoritesBulkResult>;

/// <summary>Reports how many currencies were added vs already present.</summary>
public record AddFavoritesBulkResult(int Added, int AlreadyExisted);
