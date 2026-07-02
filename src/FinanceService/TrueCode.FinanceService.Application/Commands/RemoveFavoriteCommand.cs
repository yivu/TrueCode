using MediatR;

namespace TrueCode.FinanceService.Application.Commands;

/// <summary>Removes a currency from the user's favorites.</summary>
public record RemoveFavoriteCommand(int UserId, int CurrencyId) : IRequest;
