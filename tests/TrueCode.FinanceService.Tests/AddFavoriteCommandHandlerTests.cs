using Moq;
using NUnit.Framework;
using TrueCode.FinanceService.Application.Commands;
using TrueCode.FinanceService.Domain.Entities;
using TrueCode.FinanceService.Domain.Interfaces;

namespace TrueCode.FinanceService.Tests;

[TestFixture]
public class AddFavoriteCommandHandlerTests
{
    private readonly Mock<IUserFavoriteRepository> _favoriteRepo = new();
    private readonly Mock<ICurrencyRepository> _currencyRepo = new();
    private readonly AddFavoriteCommandHandler _handler;

    public AddFavoriteCommandHandlerTests()
    {
        _handler = new AddFavoriteCommandHandler(_favoriteRepo.Object, _currencyRepo.Object);
    }

    [Test]
    public async Task WhenCurrencyExistsAndNotAlreadyFavorite_ThenAddsToFavorites()
    {
        var currency = new Currency { Id = 1, Name = "USD", Rate = 90m };
        _currencyRepo.Setup(r => r.FindByIdAsync(1, default)).ReturnsAsync(currency);
        _favoriteRepo.Setup(r => r.ExistsAsync(42, 1, default)).ReturnsAsync(false);

        await _handler.Handle(new AddFavoriteCommand(42, 1), default);

        _favoriteRepo.Verify(r => r.AddAsync(
            It.Is<UserFavorite>(f => f.UserId == 42 && f.CurrencyId == 1), default), Times.Once);
    }

    [Test]
    public void WhenCurrencyNotFound_ThenThrowsInvalidOperationException()
    {
        _currencyRepo.Setup(r => r.FindByIdAsync(99, default)).ReturnsAsync((Currency?)null);

        Assert.ThrowsAsync<InvalidOperationException>(
            () => _handler.Handle(new AddFavoriteCommand(42, 99), default));
    }

    [Test]
    public void WhenAlreadyFavorite_ThenThrowsInvalidOperationException()
    {
        var currency = new Currency { Id = 1, Name = "USD", Rate = 90m };
        _currencyRepo.Setup(r => r.FindByIdAsync(1, default)).ReturnsAsync(currency);
        _favoriteRepo.Setup(r => r.ExistsAsync(42, 1, default)).ReturnsAsync(true);

        Assert.ThrowsAsync<InvalidOperationException>(
            () => _handler.Handle(new AddFavoriteCommand(42, 1), default));
    }
}
