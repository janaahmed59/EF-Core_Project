using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;
using ShopEasy.Models.Classes;
using Microsoft.EntityFrameworkCore;
namespace ShopEasy.Data.Configurations
{
    public class ProductImageConfiguration : IEntityTypeConfiguration<ProductImage>
    {
        public void Configure(EntityTypeBuilder<ProductImage> builder)
        {
            builder.ToTable("ProductImages", "Shop");
            builder.Property(p => p.Url).IsRequired().HasMaxLength(500);
            builder.Property(p => p.AltText).IsRequired(false).HasMaxLength(200);
            builder.Property(p => p.IsPrimary).HasDefaultValue(false);
            builder.HasOne(p => p.Product)
                .WithOne(p => p.ProductImage)
                .HasForeignKey<ProductImage>(p => p.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

        }
    }
}
