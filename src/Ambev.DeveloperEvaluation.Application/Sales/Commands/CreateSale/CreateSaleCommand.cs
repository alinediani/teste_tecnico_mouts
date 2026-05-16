using Ambev.DeveloperEvaluation.Application.Sales.DTOs;
using MediatR;

namespace Ambev.DeveloperEvaluation.Application.Sales.Commands.CreateSale;

public record CreateSaleItemCommand(
    Guid ProductId,
    string ProductName,
    int Quantity,
    decimal UnitPrice);

public record CreateSaleCommand(
    Guid CustomerId,
    string CustomerName,
    Guid BranchId,
    string BranchName,
    DateTime SaleDate,
    IEnumerable<CreateSaleItemCommand> Items) : IRequest<SaleDto>;
