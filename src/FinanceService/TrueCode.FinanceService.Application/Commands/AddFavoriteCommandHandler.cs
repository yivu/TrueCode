using MediatR;
using TrueCode.FinanceService.Domain.Entities;
using TrueCode.FinanceService.Domain.Interfaces;

namespace TrueCode.FinanceService.Application.Commands;

public sealed class AddFavoriteCommandHandler(
    IUserFavoriteRepository favoriteRepository,
    ICurrencyRepository currencyRepository) : IRequestHandler<AddFavoriteCommand>
{
    public async Task Handle(AddFavoriteCommand request, CancellationToken cancellationToken)
    {
        var currency = await currencyRepository.FindByIdAsync(request.CurrencyId, cancellationToken)
            ?? throw new InvalidOperationException($"Currency {request.CurrencyId} not found.");

        if (await favoriteRepository.ExistsAsync(request.UserId, currency.Id, cancellationToken))
            throw new InvalidOperationException("Currency is already in favorites.");

        await favoriteRepository.AddAsync(
            new UserFavorite { UserId = request.UserId, CurrencyId = currency.Id },
            cancellationToken);
    }
}
