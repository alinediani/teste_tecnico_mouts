using Ambev.DeveloperEvaluation.Domain.Events;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Ambev.DeveloperEvaluation.Application.Sales.EventHandlers;

public class VendaCanceladaHandler : INotificationHandler<VendaCancelada>
{
    private readonly ILogger<VendaCanceladaHandler> _logger;

    public VendaCanceladaHandler(ILogger<VendaCanceladaHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(VendaCancelada notification, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Venda cancelada: {SaleId}", notification.SaleId);
        return Task.CompletedTask;
    }
}
