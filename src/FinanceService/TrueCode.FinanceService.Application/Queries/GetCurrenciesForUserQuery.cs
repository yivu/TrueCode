using MediatR;
using TrueCode.FinanceService.Application.DTOs;

namespace TrueCode.FinanceService.Application.Queries;

/// <summary>Returns the user's favorite currencies with current rates.</summary>
public record GetCurrenciesForUserQuery(int UserId) : IRequest<FavoritesResponse>;
