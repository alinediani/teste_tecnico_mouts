using Ambev.DeveloperEvaluation.Application.Sales.DTOs;
using Ambev.DeveloperEvaluation.Common.Exceptions;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using AutoMapper;
using MediatR;

namespace Ambev.DeveloperEvaluation.Application.Sales.Queries.GetSale;

public class GetSaleHandler : IRequestHandler<GetSaleQuery, SaleDto>
{
    private readonly ISaleReader _reader;
    private readonly IMapper _mapper;

    public GetSaleHandler(ISaleReader reader, IMapper mapper)
    {
        _reader = reader;
        _mapper = mapper;
    }

    public async Task<SaleDto> Handle(GetSaleQuery request, CancellationToken cancellationToken)
    {
        var sale = await _reader.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Domain.Entities.Sale), request.Id);

        return _mapper.Map<SaleDto>(sale);
    }
}
