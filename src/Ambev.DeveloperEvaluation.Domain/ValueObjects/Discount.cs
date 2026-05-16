namespace Ambev.DeveloperEvaluation.Domain.ValueObjects;

public record Discount(decimal Percentage)
{
    public static Discount None => new(0);
    public static Discount Ten => new(10);
    public static Discount Twenty => new(20);

    public static Discount For(int quantity) => quantity switch
    {
        >= 10 => Twenty,
        >= 4 => Ten,
        _ => None
    };

    public decimal Apply(decimal amount) => amount * (1 - Percentage / 100);
}
