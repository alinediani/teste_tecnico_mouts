using Ambev.DeveloperEvaluation.Application.Sales.DTOs;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using AutoMapper;
using MediatR;

namespace Ambev.DeveloperEvaluation.Application.Sales.Commands.CreateSale;

public class CreateSaleHandler : IRequestHandler<CreateSaleCommand, SaleDto>
{
    private readonly ISaleWriter _writer;
    private readonly IPublisher _publisher;
    private readonly IMapper _mapper;

    public CreateSaleHandler(ISaleWriter writer, IPublisher publisher, IMapper mapper)
    {
        _writer = writer;
        _publisher = publisher;
        _mapper = mapper;
    }

    public async Task<SaleDto> Handle(CreateSaleCommand request, CancellationToken cancellationToken)
    {
        var sale = new Sale(request.CustomerId, request.CustomerName, request.BranchId, request.BranchName, request.SaleDate);

        foreach (var item in request.Items)
            sale.AddItem(item.ProductId, item.ProductName, item.Quantity, item.UnitPrice);

        await _writer.CreateAsync(sale, cancellationToken);

        foreach (var domainEvent in sale.DomainEvents)
            await _publisher.Publish(domainEvent, cancellationToken);

        sale.ClearDomainEvents();

        return _mapper.Map<SaleDto>(sale);
    }
}
