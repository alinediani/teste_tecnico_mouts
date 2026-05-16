using Ambev.DeveloperEvaluation.Application.Sales.DTOs;
using MediatR;

namespace Ambev.DeveloperEvaluation.Application.Sales.Commands.UpdateSale;

public record UpdateSaleItemCommand(
    Guid ProductId,
    string ProductName,
    int Quantity,
    decimal UnitPrice);

public record UpdateSaleCommand(
    Guid Id,
    Guid CustomerId,
    string CustomerName,
    Guid BranchId,
    string BranchName,
    DateTime SaleDate,
    IEnumerable<UpdateSaleItemCommand> Items) : IRequest<SaleDto>;
