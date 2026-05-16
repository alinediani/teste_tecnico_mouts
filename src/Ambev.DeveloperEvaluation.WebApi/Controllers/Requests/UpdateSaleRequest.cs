namespace Ambev.DeveloperEvaluation.WebApi.Controllers.Requests;

public record UpdateSaleItemRequest(
    Guid ProductId,
    string ProductName,
    int Quantity,
    decimal UnitPrice);

public record UpdateSaleRequest(
    Guid CustomerId,
    string CustomerName,
    Guid BranchId,
    string BranchName,
    DateTime SaleDate,
    IEnumerable<UpdateSaleItemRequest> Items);
