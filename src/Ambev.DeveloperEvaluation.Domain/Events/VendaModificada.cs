using MediatR;

namespace Ambev.DeveloperEvaluation.Domain.Events;

public record VendaModificada(Guid SaleId) : INotification;
