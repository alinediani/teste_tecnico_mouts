using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Events;
using Ambev.DeveloperEvaluation.Domain.Exceptions;
using Ambev.DeveloperEvaluation.Unit.TestBuilders;
using FluentAssertions;

namespace Ambev.DeveloperEvaluation.Unit.Domain;

public class SaleTests
{
    [Fact]
    public void Constructor_WithValidData_RaisesVendaCriada()
    {
        var sale = new SaleBuilder().Build();

        sale.DomainEvents.Should().ContainSingle(e => e is VendaCriada);
    }

    [Fact]
    public void AddItem_WithQuantityBelow4_AppliesNoDiscount()
    {
        var sale = new SaleBuilder().Build();
        var item = sale.AddItem(Guid.NewGuid(), "Produto A", 3, 100m);

        item.Discount.Percentage.Should().Be(0);
        item.TotalAmount.Amount.Should().Be(300m);
    }

    [Fact]
    public void AddItem_WithQuantityBetween4And9_Applies10PercentDiscount()
    {
        var sale = new SaleBuilder().Build();
        var item = sale.AddItem(Guid.NewGuid(), "Produto B", 5, 100m);

        item.Discount.Percentage.Should().Be(10);
        item.TotalAmount.Amount.Should().Be(450m);
    }

    [Fact]
    public void AddItem_WithQuantityBetween10And20_Applies20PercentDiscount()
    {
        var sale = new SaleBuilder().Build();
        var item = sale.AddItem(Guid.NewGuid(), "Produto C", 10, 100m);

        item.Discount.Percentage.Should().Be(20);
        item.TotalAmount.Amount.Should().Be(800m);
    }

    [Fact]
    public void AddItem_WithQuantityAbove20_ThrowsDomainException()
    {
        var sale = new SaleBuilder().Build();

        var act = () => sale.AddItem(Guid.NewGuid(), "Produto D", 21, 100m);

        act.Should().Throw<DomainException>()
            .WithMessage("*20*");
    }

    [Fact]
    public void Cancel_WhenNotCancelled_SetsCancelledAndRaisesEvent()
    {
        var sale = new SaleBuilder().Build();
        sale.ClearDomainEvents();

        sale.Cancel();

        sale.IsCancelled.Should().BeTrue();
        sale.DomainEvents.Should().ContainSingle(e => e is VendaCancelada);
    }

    [Fact]
    public void Cancel_WhenAlreadyCancelled_ThrowsDomainException()
    {
        var sale = new SaleBuilder().Build();
        sale.Cancel();

        var act = sale.Cancel;

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void CancelItem_WithValidItemId_CancelsItemAndRaisesEvent()
    {
        var sale = new SaleBuilder().WithItem(5).Build();
        sale.ClearDomainEvents();
        var itemId = sale.Items[0].Id;

        sale.CancelItem(itemId);

        sale.Items[0].IsCancelled.Should().BeTrue();
        sale.DomainEvents.Should().ContainSingle(e => e is ItemCancelado);
    }

    [Fact]
    public void CancelItem_WithInvalidItemId_ThrowsDomainException()
    {
        var sale = new SaleBuilder().Build();

        var act = () => sale.CancelItem(Guid.NewGuid());

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void TotalAmount_ExcludesCancelledItems()
    {
        var sale = new SaleBuilder().WithItem(4, 100m).WithItem(4, 50m).Build();
        var firstItemId = sale.Items[0].Id;

        sale.CancelItem(firstItemId);

        sale.TotalAmount.Amount.Should().Be(180m);
    }

    [Fact]
    public void Update_WithValidData_RaisesVendaModificada()
    {
        var sale = new SaleBuilder().WithItem(1).Build();
        sale.ClearDomainEvents();

        sale.Update(Guid.NewGuid(), "Novo Cliente", Guid.NewGuid(), "Nova Filial", DateTime.UtcNow,
            new[] { (Guid.NewGuid(), "Produto Novo", 2, 50m) });

        sale.DomainEvents.Should().ContainSingle(e => e is VendaModificada);
    }
}
