using Ambev.DeveloperEvaluation.Domain.Entities;
using Bogus;

namespace Ambev.DeveloperEvaluation.Unit.TestBuilders;

public class SaleBuilder
{
    private readonly Faker _faker = new("pt_BR");
    private Guid _customerId = Guid.NewGuid();
    private string _customerName = string.Empty;
    private Guid _branchId = Guid.NewGuid();
    private string _branchName = string.Empty;
    private DateTime _saleDate = DateTime.UtcNow;
    private readonly List<(Guid productId, string productName, int quantity, decimal unitPrice)> _items = new();

    public SaleBuilder()
    {
        _customerName = _faker.Company.CompanyName();
        _branchName = _faker.Address.City();
    }

    public SaleBuilder WithCustomer(Guid id, string name)
    {
        _customerId = id;
        _customerName = name;
        return this;
    }

    public SaleBuilder WithItem(int quantity = 1, decimal unitPrice = 10m)
    {
        _items.Add((Guid.NewGuid(), _faker.Commerce.ProductName(), quantity, unitPrice));
        return this;
    }

    public Sale Build()
    {
        var sale = new Sale(_customerId, _customerName, _branchId, _branchName, _saleDate);
        foreach (var item in _items)
            sale.AddItem(item.productId, item.productName, item.quantity, item.unitPrice);
        return sale;
    }
}
