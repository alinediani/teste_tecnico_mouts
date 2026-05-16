using Ambev.DeveloperEvaluation.Application.Sales.DTOs;
using Ambev.DeveloperEvaluation.Common.Exceptions;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using AutoMapper;
using MediatR;

namespace Ambev.DeveloperEvaluation.Application.Sales.Commands.UpdateSale;

public class UpdateSaleHandler : IRequestHandler<UpdateSaleCommand, SaleDto>
{
    private readonly ISaleRepository _repository;
    private readonly IPublisher _publisher;
    private readonly IMapper _mapper;

    public UpdateSaleHandler(ISaleRepository repository, IPublisher publisher, IMapper mapper)
    {
        _repository = repository;
        _publisher = publisher;
        _mapper = mapper;
    }

    public async Task<SaleDto> Handle(UpdateSaleCommand request, CancellationToken cancellationToken)
    {
        var sale = await _repository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Domain.Entities.Sale), request.Id);

        var items = request.Items.Select(i => (i.ProductId, i.ProductName, i.Quantity, i.UnitPrice));
        sale.Update(request.CustomerId, request.CustomerName, request.BranchId, request.BranchName, request.SaleDate, items);

        await _repository.UpdateAsync(sale, cancellationToken);

        foreach (var domainEvent in sale.DomainEvents)
            await _publisher.Publish(domainEvent, cancellationToken);

        sale.ClearDomainEvents();

        return _mapper.Map<SaleDto>(sale);
    }
}
