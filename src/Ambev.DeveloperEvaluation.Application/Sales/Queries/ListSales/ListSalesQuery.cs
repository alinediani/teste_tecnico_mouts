using Ambev.DeveloperEvaluation.Application.Sales.DTOs;
using Ambev.DeveloperEvaluation.Common.Models;
using MediatR;

namespace Ambev.DeveloperEvaluation.Application.Sales.Queries.ListSales;

public record ListSalesQuery(int Page = 1, int PageSize = 10) : IRequest<PaginatedList<SaleDto>>;
