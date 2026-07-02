using FluentAssertions;
using Moq;
using NUnit.Framework;
using TrueCode.FinanceService.Application.DTOs;
using TrueCode.FinanceService.Application.Queries;
using TrueCode.FinanceService.Domain.Entities;
using TrueCode.FinanceService.Domain.Interfaces;

namespace TrueCode.FinanceService.Tests;

[TestFixture]
public class GetCurrenciesForUserQueryHandlerTests
{
    private readonly Mock<IUserFavoriteRepository> _favoriteRepo = new();
    private readonly GetCurrenciesForUserQueryHandler _handler;

    public GetCurrenciesForUserQueryHandlerTests()
    {
        _handler = new GetCurrenciesForUserQueryHandler(_favoriteRepo.Object);
    }

    [Test]
    public async Task WhenUserHasFavorites_ThenReturnsFavoriteCurrencies()
    {
        var usd = new Currency { Id = 1, Name = "USD", Rate = 90.5m };
        var eur = new Currency { Id = 2, Name = "EUR", Rate = 100.2m };

        _favoriteRepo.Setup(r => r.GetByUserIdAsync(42, default))
            .ReturnsAsync(
            [
                new UserFavorite { Id = 1, UserId = 42, CurrencyId = 1, Currency = usd },
                new UserFavorite { Id = 2, UserId = 42, CurrencyId = 2, Currency = eur }
            ]);

        var result = await _handler.Handle(new GetCurrenciesForUserQuery(42), default);

        result.Currencies.Should().HaveCount(2);
        result.Currencies[0].Should().BeEquivalentTo(new CurrencyDto(1, "USD", 90.5m));
        result.Currencies[1].Should().BeEquivalentTo(new CurrencyDto(2, "EUR", 100.2m));
    }

    [Test]
    public async Task WhenUserHasNoFavorites_ThenReturnsEmptyList()
    {
        _favoriteRepo.Setup(r => r.GetByUserIdAsync(42, default)).ReturnsAsync([]);

        var result = await _handler.Handle(new GetCurrenciesForUserQuery(42), default);

        result.Currencies.Should().BeEmpty();
    }
}
