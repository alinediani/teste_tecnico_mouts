using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Exceptions;
using FluentAssertions;

namespace Ambev.DeveloperEvaluation.Unit.Domain;

public class SaleItemTests
{
    [Theory]
    [InlineData(1, 0)]
    [InlineData(3, 0)]
    [InlineData(4, 10)]
    [InlineData(9, 10)]
    [InlineData(10, 20)]
    [InlineData(20, 20)]
    public void Constructor_DiscountTier_MatchesQuantityRule(int quantity, decimal expectedPercentage)
    {
        var item = new SaleItem(Guid.NewGuid(), "Produto", quantity, 100m);

        item.Discount.Percentage.Should().Be(expectedPercentage);
    }

    [Fact]
    public void Constructor_WithZeroQuantity_ThrowsDomainException()
    {
        var act = () => new SaleItem(Guid.NewGuid(), "Produto", 0, 100m);

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Constructor_WithQuantityAbove20_ThrowsDomainException()
    {
        var act = () => new SaleItem(Guid.NewGuid(), "Produto", 21, 100m);

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Cancel_SetsCancelledFlag()
    {
        var item = new SaleItem(Guid.NewGuid(), "Produto", 5, 100m);

        item.Cancel();

        item.IsCancelled.Should().BeTrue();
    }

    [Fact]
    public void TotalAmount_WithDiscount_IsCorrectlyCalculated()
    {
        var item = new SaleItem(Guid.NewGuid(), "Produto", 10, 50m);

        item.TotalAmount.Amount.Should().Be(400m);
    }
}
