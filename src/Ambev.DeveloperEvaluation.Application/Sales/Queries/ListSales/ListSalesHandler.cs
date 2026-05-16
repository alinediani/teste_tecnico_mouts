using Ambev.DeveloperEvaluation.Application.Sales.DTOs;
using Ambev.DeveloperEvaluation.Common.Models;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using AutoMapper;
using MediatR;

namespace Ambev.DeveloperEvaluation.Application.Sales.Queries.ListSales;

public class ListSalesHandler : IRequestHandler<ListSalesQuery, PaginatedList<SaleDto>>
{
    private readonly ISaleReader _reader;
    private readonly IMapper _mapper;

    public ListSalesHandler(ISaleReader reader, IMapper mapper)
    {
        _reader = reader;
        _mapper = mapper;
    }

    public async Task<PaginatedList<SaleDto>> Handle(ListSalesQuery request, CancellationToken cancellationToken)
    {
        var (items, total) = await _reader.ListAsync(request.Page, request.PageSize, cancellationToken);
        var dtos = _mapper.Map<IEnumerable<SaleDto>>(items);
        return new PaginatedList<SaleDto>(dtos, total, request.Page, request.PageSize);
    }
}
