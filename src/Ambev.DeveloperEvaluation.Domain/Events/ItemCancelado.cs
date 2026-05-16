using MediatR;

namespace Ambev.DeveloperEvaluation.Domain.Events;

public record ItemCancelado(Guid SaleId, Guid ItemId) : INotification;
