using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;
using ShopEasy.Models.Classes;
using ShopEasy.Data;
using Microsoft.EntityFrameworkCore;
namespace ShopEasy.Data.Configurations
{
    public class ProductTagConfiguration : IEntityTypeConfiguration<ProductTag>
    {
        public void Configure(EntityTypeBuilder<ProductTag> builder)
        {
            builder.ToTable("ProductTags", "Shop");

            builder.HasKey(k => new { k.ProductId, k.TagId });

            builder.HasOne(p => p.Product)
                 .WithMany(pt => pt.ProductTags)
                 .HasForeignKey(p => p.ProductId);

            builder.HasOne(t => t.Tag)
                    .WithMany(pt => pt.ProductTags)
                    .HasForeignKey(t => t.TagId);
        }
    }
}
