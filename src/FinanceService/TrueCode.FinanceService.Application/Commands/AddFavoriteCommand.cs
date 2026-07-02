using MediatR;

namespace TrueCode.FinanceService.Application.Commands;

/// <summary>Adds a currency to the user's favorites.</summary>
public record AddFavoriteCommand(int UserId, int CurrencyId) : IRequest;
