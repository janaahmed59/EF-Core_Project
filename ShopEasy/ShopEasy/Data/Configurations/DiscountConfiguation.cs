using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopEasy.Models.Classes;
namespace ShopEasy.Data.Configurations
{
    public class DiscountConfiguation : IEntityTypeConfiguration<Discount>
    {
        public void Configure(EntityTypeBuilder<Discount> builder)
        {
            builder.ToTable("Discounts", "Shop");

            builder.Property(p => p.DiscountId)
                   .HasDefaultValueSql("NEXT VALUE FOR Shop.DiscountSeq");

            builder.Property(p => p.Code)
                   .IsRequired().HasMaxLength(30);
            builder.HasIndex(p => p.Code).IsUnique().HasDatabaseName("IX_Discounts_Code");

            builder.Property(p => p.Percentage).HasColumnType("decimal(5,2)");
            builder.Property(p => p.IsActive).HasDefaultValue(true);

            builder.Property(p => p.MaxUses).HasDefaultValue(100);
        }
    }
}
