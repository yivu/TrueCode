using FluentAssertions;
using Moq;
using NUnit.Framework;
using TrueCode.FinanceService.Application.Commands;
using TrueCode.FinanceService.Domain.Interfaces;

namespace TrueCode.FinanceService.Tests;

[TestFixture]
public class RemoveFavoritesBulkCommandHandlerTests
{
    private readonly Mock<IUserFavoriteRepository> _favoriteRepo = new();
    private readonly RemoveFavoritesBulkCommandHandler _handler;

    public RemoveFavoritesBulkCommandHandlerTests()
    {
        _handler = new RemoveFavoritesBulkCommandHandler(_favoriteRepo.Object);
    }

    [Test]
    public async Task WhenAllCurrenciesAreFavorited_ThenRemovesAll()
    {
        _favoriteRepo.Setup(r => r.RemoveRangeAsync(42, It.IsAny<IEnumerable<int>>(), default))
            .ReturnsAsync(3);

        var result = await _handler.Handle(new RemoveFavoritesBulkCommand(42, [1, 2, 3]), default);

        result.Removed.Should().Be(3);
        result.NotFound.Should().Be(0);
    }

    [Test]
    public async Task WhenSomeCurrenciesNotFavorited_ThenReportsNotFound()
    {
        _favoriteRepo.Setup(r => r.RemoveRangeAsync(42, It.IsAny<IEnumerable<int>>(), default))
            .ReturnsAsync(1);

        var result = await _handler.Handle(new RemoveFavoritesBulkCommand(42, [1, 2]), default);

        result.Removed.Should().Be(1);
        result.NotFound.Should().Be(1);
    }

    [Test]
    public async Task WhenNoCurrenciesAreFavorited_ThenRemovesNone()
    {
        _favoriteRepo.Setup(r => r.RemoveRangeAsync(42, It.IsAny<IEnumerable<int>>(), default))
            .ReturnsAsync(0);

        var result = await _handler.Handle(new RemoveFavoritesBulkCommand(42, [1, 2]), default);

        result.Removed.Should().Be(0);
        result.NotFound.Should().Be(2);
    }

    [Test]
    public async Task WhenDuplicateIdsInRequest_ThenDeduplicated()
    {
        _favoriteRepo.Setup(r => r.RemoveRangeAsync(42, It.IsAny<IEnumerable<int>>(), default))
            .ReturnsAsync(1);

        var result = await _handler.Handle(new RemoveFavoritesBulkCommand(42, [1, 1, 1]), default);

        result.Removed.Should().Be(1);
        result.NotFound.Should().Be(0);
        _favoriteRepo.Verify(r => r.RemoveRangeAsync(
            42, It.Is<IEnumerable<int>>(ids => ids.Count() == 1), default), Times.Once);
    }
}
