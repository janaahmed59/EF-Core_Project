using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;
using ShopEasy.Models.Classes;
using Microsoft.EntityFrameworkCore;
namespace ShopEasy.Data.Configurations
{
    public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
    {
        public void Configure(EntityTypeBuilder<OrderItem> builder)
        {
            builder.ToTable("OrderItems", "Shop");
            builder.Property(p => p.UnitPrice).HasColumnType("decimal(18,2)");
            builder.Property(p => p.Quantity).IsRequired();
            builder.HasIndex(p => new { p.OrderId, p.ProductId })
                   .HasDatabaseName("IX_OrderItems_Order_Product");
            builder.HasOne(p => p.Order)
                   .WithMany(p => p.OrderItems)
                   .HasForeignKey(p => p.OrderId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(p => p.Product)
                   .WithMany(p => p.OrderItems)
                   .HasForeignKey(p => p.ProductId)
                   .OnDelete(DeleteBehavior.Restrict);

        }
    }
}
