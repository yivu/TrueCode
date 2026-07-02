using MediatR;
using TrueCode.FinanceService.Domain.Entities;
using TrueCode.FinanceService.Domain.Interfaces;

namespace TrueCode.FinanceService.Application.Commands;

public sealed class AddFavoritesBulkCommandHandler(
    IUserFavoriteRepository favoriteRepository,
    ICurrencyRepository currencyRepository) : IRequestHandler<AddFavoritesBulkCommand, AddFavoritesBulkResult>
{
    public async Task<AddFavoritesBulkResult> Handle(AddFavoritesBulkCommand request, CancellationToken cancellationToken)
    {
        var requestedIds = request.CurrencyIds.Distinct().ToList();

        var foundCurrencies = await currencyRepository.FindByIdsAsync(requestedIds, cancellationToken);
        var foundIds = foundCurrencies.Select(c => c.Id).ToHashSet();

        var missing = requestedIds.Except(foundIds).ToList();
        if (missing.Count > 0)
            throw new InvalidOperationException(
                $"Currencies not found: {string.Join(", ", missing)}.");

        var existingIds = await favoriteRepository.GetFavoriteCurrencyIdsAsync(request.UserId, cancellationToken);
        var toAdd = foundCurrencies
            .Where(c => !existingIds.Contains(c.Id))
            .Select(c => new UserFavorite { UserId = request.UserId, CurrencyId = c.Id })
            .ToList();

        if (toAdd.Count > 0)
            await favoriteRepository.AddRangeAsync(toAdd, cancellationToken);

        return new AddFavoritesBulkResult(Added: toAdd.Count, AlreadyExisted: requestedIds.Count - toAdd.Count);
    }
}
