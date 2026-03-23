using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopEasy.Models.Classes;
namespace ShopEasy.Data.Configurations
{
    public class PayementConfiguration : IEntityTypeConfiguration<Payement>
    {
        public void Configure(EntityTypeBuilder<Payement> builder)
        {
            builder.ToTable("Payements", "Shop");
            builder.Property(p => p.Method).IsRequired().HasMaxLength(50);
            builder.Property(p => p.Status).HasConversion<string>()
                   .HasMaxLength(30);

            builder.Property(p => p.Amount).HasColumnType("decimal(18,2)");
            builder.HasOne(p => p.Order)
                   .WithOne(p => p.Payement)
                   .HasForeignKey<Payement>(p => p.OrderId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
