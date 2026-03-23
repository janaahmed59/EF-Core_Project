using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopEasy.Models.Classes;
namespace ShopEasy.Data.Configurations
{
    public class ReviewConfiguration : IEntityTypeConfiguration<Review>
    {
        public void Configure(EntityTypeBuilder<Review> builder)
        {
            builder.ToTable("Reviews", "Shop");

            builder.Property(p => p.Rating).IsRequired();
            builder.Property(p => p.Comment).IsRequired(false).HasMaxLength(1000);
            builder.Property(p => p.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
            builder.HasIndex(p => new { p.ProductId, p.CustomerId })
                   .HasDatabaseName("IX_Reviews_Product_Customer");

            builder.HasOne(p => p.Product)
                   .WithMany(r => r.Reviews)
                   .HasForeignKey(p => p.ProductId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(p => p.Customer)
                   .WithMany(c => c.Reviews)
                   .HasForeignKey(p => p.CustomerId)
                   .OnDelete(DeleteBehavior.Restrict);
        }

    }
}
