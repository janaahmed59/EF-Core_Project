    using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;
using ShopEasy.Models.Classes;
using Microsoft.EntityFrameworkCore;
namespace ShopEasy.Data.Configurations
{
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.ToTable("Products", "Shop");
            builder.Property(p => p.Price).HasColumnType("decimal(18,2)");

            builder.Property(p => p.IsActive).HasDefaultValue(true);
            builder.Property(p => p.DisplayName).HasComputedColumnSql("[Name] + ' (' + [SKU] + ')'", stored: true);

            builder.HasQueryFilter(p => p.IsActive);// so inactive Products are never returned
            builder.HasIndex(p => p.SKU).IsUnique().HasDatabaseName("IX_Products_SKU");

            builder.HasOne(p => p.Category)
                   .WithMany(p => p.Products)
                   .HasForeignKey(p => p.CategoryId)
                   .OnDelete(DeleteBehavior.Restrict);  

        }
    }
}
