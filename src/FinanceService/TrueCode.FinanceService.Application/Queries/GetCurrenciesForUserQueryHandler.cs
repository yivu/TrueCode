using MediatR;
using TrueCode.FinanceService.Application.DTOs;
using TrueCode.FinanceService.Domain.Interfaces;

namespace TrueCode.FinanceService.Application.Queries;

public sealed class GetCurrenciesForUserQueryHandler(IUserFavoriteRepository favoriteRepository)
    : IRequestHandler<GetCurrenciesForUserQuery, FavoritesResponse>
{
    public async Task<FavoritesResponse> Handle(GetCurrenciesForUserQuery request, CancellationToken cancellationToken)
    {
        var favorites = await favoriteRepository.GetByUserIdAsync(request.UserId, cancellationToken);

        var dtos = favorites
            .Where(f => f.Currency is not null)
            .Select(f => new CurrencyDto(f.Currency!.Id, f.Currency.Name, f.Currency.Rate))
            .ToList();

        return new FavoritesResponse(dtos);
    }
}
