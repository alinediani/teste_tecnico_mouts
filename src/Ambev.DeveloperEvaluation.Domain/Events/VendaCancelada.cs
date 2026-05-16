using MediatR;

namespace Ambev.DeveloperEvaluation.Domain.Events;

public record VendaCancelada(Guid SaleId) : INotification;
