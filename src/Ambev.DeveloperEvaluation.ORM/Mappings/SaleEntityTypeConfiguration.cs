using Ambev.DeveloperEvaluation.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ambev.DeveloperEvaluation.ORM.Mappings;

public class SaleEntityTypeConfiguration : IEntityTypeConfiguration<Sale>
{
    public void Configure(EntityTypeBuilder<Sale> builder)
    {
        builder.ToTable("sales");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).HasColumnName("id");
        builder.Property(e => e.SaleNumber).HasColumnName("sale_number").HasMaxLength(20).IsRequired();
        builder.HasIndex(e => e.SaleNumber).IsUnique();
        builder.Property(e => e.SaleDate).HasColumnName("sale_date").IsRequired();
        builder.Property(e => e.CustomerId).HasColumnName("customer_id").IsRequired();
        builder.Property(e => e.CustomerName).HasColumnName("customer_name").HasMaxLength(200).IsRequired();
        builder.Property(e => e.BranchId).HasColumnName("branch_id").IsRequired();
        builder.Property(e => e.BranchName).HasColumnName("branch_name").HasMaxLength(200).IsRequired();
        builder.Property(e => e.IsCancelled).HasColumnName("is_cancelled");

        builder.OwnsOne(e => e.TotalAmount, t =>
        {
            t.Property(x => x.Amount).HasColumnName("total_amount").HasColumnType("numeric(18,2)");
            t.Property(x => x.Currency).HasColumnName("total_amount_currency").HasMaxLength(3);
        });

        builder.HasMany(e => e.Items)
            .WithOne()
            .HasForeignKey("sale_id")
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(e => e.Items)
            .UsePropertyAccessMode(PropertyAccessMode.Field)
            .HasField("_items");
    }
}
