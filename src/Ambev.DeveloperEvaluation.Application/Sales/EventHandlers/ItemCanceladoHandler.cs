using Ambev.DeveloperEvaluation.Domain.Events;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Ambev.DeveloperEvaluation.Application.Sales.EventHandlers;

public class ItemCanceladoHandler : INotificationHandler<ItemCancelado>
{
    private readonly ILogger<ItemCanceladoHandler> _logger;

    public ItemCanceladoHandler(ILogger<ItemCanceladoHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(ItemCancelado notification, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Item cancelado: {ItemId} | Venda: {SaleId}", notification.ItemId, notification.SaleId);
        return Task.CompletedTask;
    }
}
