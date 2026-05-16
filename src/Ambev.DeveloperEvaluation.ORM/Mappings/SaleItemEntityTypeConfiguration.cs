using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ambev.DeveloperEvaluation.ORM.Mappings;

public class SaleItemEntityTypeConfiguration : IEntityTypeConfiguration<SaleItem>
{
    public void Configure(EntityTypeBuilder<SaleItem> builder)
    {
        builder.ToTable("sale_items");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).HasColumnName("id");
        builder.Property(e => e.ProductId).HasColumnName("product_id").IsRequired();
        builder.Property(e => e.ProductName).HasColumnName("product_name").HasMaxLength(200).IsRequired();
        builder.Property(e => e.IsCancelled).HasColumnName("is_cancelled");

        builder.OwnsOne(e => e.Quantity, q =>
        {
            q.Property(x => x.Value).HasColumnName("quantity");
        });

        builder.OwnsOne(e => e.UnitPrice, p =>
        {
            p.Property(x => x.Amount).HasColumnName("unit_price").HasColumnType("numeric(18,2)");
            p.Property(x => x.Currency).HasColumnName("unit_price_currency").HasMaxLength(3);
        });

        builder.OwnsOne(e => e.Discount, d =>
        {
            d.Property(x => x.Percentage).HasColumnName("discount_percentage").HasColumnType("numeric(5,2)");
        });

        builder.OwnsOne(e => e.TotalAmount, t =>
        {
            t.Property(x => x.Amount).HasColumnName("total_amount").HasColumnType("numeric(18,2)");
            t.Property(x => x.Currency).HasColumnName("total_amount_currency").HasMaxLength(3);
        });
    }
}
