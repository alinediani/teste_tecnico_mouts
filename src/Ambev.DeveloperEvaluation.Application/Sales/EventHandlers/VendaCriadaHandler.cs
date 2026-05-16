using Ambev.DeveloperEvaluation.Domain.Events;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Ambev.DeveloperEvaluation.Application.Sales.EventHandlers;

public class VendaCriadaHandler : INotificationHandler<VendaCriada>
{
    private readonly ILogger<VendaCriadaHandler> _logger;

    public VendaCriadaHandler(ILogger<VendaCriadaHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(VendaCriada notification, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Venda criada: {SaleId} | Número: {SaleNumber}", notification.SaleId, notification.SaleNumber);
        return Task.CompletedTask;
    }
}
