namespace Ambev.DeveloperEvaluation.Domain.ValueObjects;

public record Money(decimal Amount, string Currency = "BRL")
{
    public static Money From(decimal amount) => new(amount);
    public static Money Zero => new(0);

    public static Money operator +(Money a, Money b) => new(a.Amount + b.Amount, a.Currency);
    public static Money operator *(Money money, int multiplier) => new(money.Amount * multiplier, money.Currency);
}
