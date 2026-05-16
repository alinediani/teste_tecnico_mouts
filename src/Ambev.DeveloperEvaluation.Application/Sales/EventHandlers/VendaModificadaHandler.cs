using Ambev.DeveloperEvaluation.Domain.Events;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Ambev.DeveloperEvaluation.Application.Sales.EventHandlers;

public class VendaModificadaHandler : INotificationHandler<VendaModificada>
{
    private readonly ILogger<VendaModificadaHandler> _logger;

    public VendaModificadaHandler(ILogger<VendaModificadaHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(VendaModificada notification, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Venda modificada: {SaleId}", notification.SaleId);
        return Task.CompletedTask;
    }
}
