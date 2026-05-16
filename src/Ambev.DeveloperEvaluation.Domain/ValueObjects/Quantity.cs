using Ambev.DeveloperEvaluation.Domain.Exceptions;

namespace Ambev.DeveloperEvaluation.Domain.ValueObjects;

public record Quantity
{
    public int Value { get; }

    public Quantity(int value)
    {
        if (value <= 0)
            throw new DomainException("Quantidade deve ser maior que zero.");
        if (value > 20)
            throw new DomainException("Não é permitido vender mais de 20 itens idênticos por pedido.");
        Value = value;
    }

    public static implicit operator int(Quantity q) => q.Value;
}
