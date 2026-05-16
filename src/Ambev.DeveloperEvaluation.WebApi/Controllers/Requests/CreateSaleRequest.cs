namespace Ambev.DeveloperEvaluation.WebApi.Controllers.Requests;

public record CreateSaleItemRequest(
    Guid ProductId,
    string ProductName,
    int Quantity,
    decimal UnitPrice);

public record CreateSaleRequest(
    Guid CustomerId,
    string CustomerName,
    Guid BranchId,
    string BranchName,
    DateTime SaleDate,
    IEnumerable<CreateSaleItemRequest> Items);
