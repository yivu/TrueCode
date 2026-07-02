using MediatR;
using TrueCode.FinanceService.Domain.Interfaces;

namespace TrueCode.FinanceService.Application.Commands;

public sealed class RemoveFavoritesBulkCommandHandler(IUserFavoriteRepository favoriteRepository)
    : IRequestHandler<RemoveFavoritesBulkCommand, RemoveFavoritesBulkResult>
{
    public async Task<RemoveFavoritesBulkResult> Handle(RemoveFavoritesBulkCommand request, CancellationToken cancellationToken)
    {
        var requestedIds = request.CurrencyIds.Distinct().ToList();

        var removed = await favoriteRepository.RemoveRangeAsync(request.UserId, requestedIds, cancellationToken);

        return new RemoveFavoritesBulkResult(Removed: removed, NotFound: requestedIds.Count - removed);
    }
}
