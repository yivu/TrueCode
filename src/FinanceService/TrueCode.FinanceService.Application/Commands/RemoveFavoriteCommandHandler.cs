using MediatR;
using TrueCode.FinanceService.Domain.Interfaces;

namespace TrueCode.FinanceService.Application.Commands;

public sealed class RemoveFavoriteCommandHandler(IUserFavoriteRepository favoriteRepository)
{
    public async Task Handle(RemoveFavoriteCommand request, CancellationToken cancellationToken)
    {
        var removed = await favoriteRepository.RemoveAsync(request.UserId, request.CurrencyId, cancellationToken);
        if (!removed)
            throw new InvalidOperationException($"Favorite currency {request.CurrencyId} not found for user {request.UserId}.");
    }
}
