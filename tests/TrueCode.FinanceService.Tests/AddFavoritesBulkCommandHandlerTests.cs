using FluentAssertions;
using Moq;
using NUnit.Framework;
using TrueCode.FinanceService.Application.Commands;
using TrueCode.FinanceService.Domain.Entities;
using TrueCode.FinanceService.Domain.Interfaces;

namespace TrueCode.FinanceService.Tests;

[TestFixture]
public class AddFavoritesBulkCommandHandlerTests
{
    private readonly Mock<IUserFavoriteRepository> _favoriteRepo = new();
    private readonly Mock<ICurrencyRepository> _currencyRepo = new();
    private readonly AddFavoritesBulkCommandHandler _handler;

    public AddFavoritesBulkCommandHandlerTests()
    {
        _handler = new AddFavoritesBulkCommandHandler(_favoriteRepo.Object, _currencyRepo.Object);
    }

    [Test]
    public async Task WhenAllCurrenciesExistAndNoneAreFavorites_ThenAddsAll()
    {
        var currencies = new List<Currency>
        {
            new() { Id = 1, Name = "USD", Rate = 1m },
            new() { Id = 2, Name = "EUR", Rate = 0.9m }
        };
        _currencyRepo.Setup(r => r.FindByIdsAsync(It.IsAny<IEnumerable<int>>(), default))
            .ReturnsAsync(currencies);
        _favoriteRepo.Setup(r => r.GetFavoriteCurrencyIdsAsync(42, default))
            .ReturnsAsync([]);

        var result = await _handler.Handle(new AddFavoritesBulkCommand(42, [1, 2]), default);

        result.Added.Should().Be(2);
        result.AlreadyExisted.Should().Be(0);
        _favoriteRepo.Verify(r => r.AddRangeAsync(
            It.Is<IEnumerable<UserFavorite>>(list => list.Count() == 2), default), Times.Once);
    }

    [Test]
    public async Task WhenSomeCurrenciesAlreadyFavorited_ThenOnlyAddsNew()
    {
        var currencies = new List<Currency>
        {
            new() { Id = 1, Name = "USD", Rate = 1m },
            new() { Id = 2, Name = "EUR", Rate = 0.9m }
        };
        _currencyRepo.Setup(r => r.FindByIdsAsync(It.IsAny<IEnumerable<int>>(), default))
            .ReturnsAsync(currencies);
        _favoriteRepo.Setup(r => r.GetFavoriteCurrencyIdsAsync(42, default))
            .ReturnsAsync([1]);

        var result = await _handler.Handle(new AddFavoritesBulkCommand(42, [1, 2]), default);

        result.Added.Should().Be(1);
        result.AlreadyExisted.Should().Be(1);
        _favoriteRepo.Verify(r => r.AddRangeAsync(
            It.Is<IEnumerable<UserFavorite>>(list =>
                list.Count() == 1 && list.Any(f => f.CurrencyId == 2)), default), Times.Once);
    }

    [Test]
    public async Task WhenAllCurrenciesAlreadyFavorited_ThenAddsNone()
    {
        var currencies = new List<Currency>
        {
            new() { Id = 1, Name = "USD", Rate = 1m },
            new() { Id = 2, Name = "EUR", Rate = 0.9m }
        };
        _currencyRepo.Setup(r => r.FindByIdsAsync(It.IsAny<IEnumerable<int>>(), default))
            .ReturnsAsync(currencies);
        _favoriteRepo.Setup(r => r.GetFavoriteCurrencyIdsAsync(42, default))
            .ReturnsAsync([1, 2]);

        var result = await _handler.Handle(new AddFavoritesBulkCommand(42, [1, 2]), default);

        result.Added.Should().Be(0);
        result.AlreadyExisted.Should().Be(2);
        _favoriteRepo.Verify(r => r.AddRangeAsync(It.IsAny<IEnumerable<UserFavorite>>(), default), Times.Never);
    }

    [Test]
    public async Task WhenDuplicateIdsInRequest_ThenDeduplicated()
    {
        var currencies = new List<Currency> { new() { Id = 1, Name = "USD", Rate = 1m } };
        _currencyRepo.Setup(r => r.FindByIdsAsync(It.IsAny<IEnumerable<int>>(), default))
            .ReturnsAsync(currencies);
        _favoriteRepo.Setup(r => r.GetFavoriteCurrencyIdsAsync(42, default))
            .ReturnsAsync([]);

        var result = await _handler.Handle(new AddFavoritesBulkCommand(42, [1, 1, 1]), default);

        result.Added.Should().Be(1);
        _favoriteRepo.Verify(r => r.AddRangeAsync(
            It.Is<IEnumerable<UserFavorite>>(list => list.Count() == 1), default), Times.Once);
    }

    [Test]
    public void WhenAnyCurrencyNotFound_ThenThrowsInvalidOperationException()
    {
        _currencyRepo.Setup(r => r.FindByIdsAsync(It.IsAny<IEnumerable<int>>(), default))
            .ReturnsAsync([new Currency { Id = 1, Name = "USD", Rate = 1m }]);

        Assert.ThrowsAsync<InvalidOperationException>(
            () => _handler.Handle(new AddFavoritesBulkCommand(42, [1, 99]), default));
    }
}
