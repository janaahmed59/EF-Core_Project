using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopEasy.Models.Classes;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace ShopEasy.Data.Configurations
{
    public class CustomerProfileConfiguration : IEntityTypeConfiguration<CustomerProfile>
    {
        public void Configure(EntityTypeBuilder<CustomerProfile> builder)
        {
            //Rule 1 -> Map to table Customers under schema shop
            builder.ToTable("CustomerProfiles", "Shop");

            builder.Property(c => c.Address).HasMaxLength(300);
            builder.Property(c => c.City).HasMaxLength(100);
            builder.Property(c => c.PostalCode).HasMaxLength(20);

            builder.Property(c => c.NationalId).HasColumnType("nchar(14)").HasMaxLength(30);

            builder.HasOne(c => c.Customer)
                   .WithOne(c => c.CustomerProfile)
                   .HasForeignKey<CustomerProfile>(c => c.CustomerId)  // imp
                   .OnDelete(DeleteBehavior.Cascade);

        }
    }
}
