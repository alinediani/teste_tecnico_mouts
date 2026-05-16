using MediatR;

namespace Ambev.DeveloperEvaluation.Domain.Events;

public record VendaCriada(Guid SaleId, string SaleNumber) : INotification;
