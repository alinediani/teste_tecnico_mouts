using Ambev.DeveloperEvaluation.Domain.Events;
using Ambev.DeveloperEvaluation.Domain.Exceptions;
using Ambev.DeveloperEvaluation.Domain.ValueObjects;
using MediatR;

namespace Ambev.DeveloperEvaluation.Domain.Entities;

public class Sale
{
    private List<SaleItem> _items = new();
    private List<INotification> _domainEvents = new();

    public Guid Id { get; private set; }
    public string SaleNumber { get; private set; } = string.Empty;
    public DateTime SaleDate { get; private set; }
    public Guid CustomerId { get; private set; }
    public string CustomerName { get; private set; } = string.Empty;
    public Guid BranchId { get; private set; }
    public string BranchName { get; private set; } = string.Empty;
    public Money TotalAmount { get; private set; } = Money.Zero;
    public bool IsCancelled { get; private set; }

    public IReadOnlyList<SaleItem> Items => _items.AsReadOnly();
    public IReadOnlyList<INotification> DomainEvents => _domainEvents.AsReadOnly();

    private Sale() { }

    public Sale(Guid customerId, string customerName, Guid branchId, string branchName, DateTime saleDate)
    {
        Id = Guid.NewGuid();
        SaleNumber = GenerateSaleNumber();
        CustomerId = customerId;
        CustomerName = customerName;
        BranchId = branchId;
        BranchName = branchName;
        SaleDate = saleDate;

        _domainEvents.Add(new VendaCriada(Id, SaleNumber));
    }

    public SaleItem AddItem(Guid productId, string productName, int quantity, decimal unitPrice)
    {
        var item = new SaleItem(productId, productName, quantity, unitPrice);
        _items.Add(item);
        RecalculateTotal();
        return item;
    }

    public void Update(Guid customerId, string customerName, Guid branchId, string branchName, DateTime saleDate, IEnumerable<(Guid productId, string productName, int quantity, decimal unitPrice)> items)
    {
        CustomerId = customerId;
        CustomerName = customerName;
        BranchId = branchId;
        BranchName = branchName;
        SaleDate = saleDate;

        _items = items.Select(i => new SaleItem(i.productId, i.productName, i.quantity, i.unitPrice)).ToList();
        RecalculateTotal();

        _domainEvents.Add(new VendaModificada(Id));
    }

    public void Cancel()
    {
        if (IsCancelled)
            throw new DomainException("Venda já está cancelada.");

        IsCancelled = true;
        _domainEvents.Add(new VendaCancelada(Id));
    }

    public void CancelItem(Guid itemId)
    {
        var item = _items.FirstOrDefault(i => i.Id == itemId)
            ?? throw new DomainException($"Item {itemId} não encontrado na venda.");

        if (item.IsCancelled)
            throw new DomainException("Item já está cancelado.");

        item.Cancel();
        RecalculateTotal();
        _domainEvents.Add(new ItemCancelado(Id, itemId));
    }

    public void ClearDomainEvents() => _domainEvents.Clear();

    private void RecalculateTotal()
    {
        TotalAmount = Money.From(_items.Where(i => !i.IsCancelled).Sum(i => i.TotalAmount.Amount));
    }

    private static string GenerateSaleNumber() =>
        $"S{Guid.NewGuid():N}"[..9].ToUpper();
}
