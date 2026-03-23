using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;
using ShopEasy.Models.Classes;
using Microsoft.EntityFrameworkCore;
namespace ShopEasy.Data.Configurations
{
    public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
    {
        public void Configure(EntityTypeBuilder<Customer> builder)
        {
            //Rule 1 -> Map to table Customers under schema shop
            builder.ToTable("Customers", "Shop");

            builder.HasKey(x => x.CustomerId).HasName("Customer_Id");
            builder.Property(c => c.FullName).IsRequired()
                    .HasMaxLength(150)
                    .HasColumnName("Full_Name")
                    .HasComment("Customer full legal name");

            builder.Property(c => c.Email).IsRequired()
                .HasMaxLength(250);

            // index must be in its own builder
            builder.HasIndex(c => c.Email)
                    .IsUnique()
                    .HasDatabaseName("IX_Customers_Email");

            builder.Property(c => c.PhoneNumber).IsRequired(false)
                    .HasMaxLength(250);

            builder.Property(c => c.CreatedAt).HasDefaultValueSql("GETUTCDATE()");   
        }
    }
}
