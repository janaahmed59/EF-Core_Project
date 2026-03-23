using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopEasy.Models.Classes;
using System;
using System.Collections.Generic;
using System.Runtime.Intrinsics.X86;
using System.Text;

namespace ShopEasy.Data.Configurations
{
    public class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.ToTable("Categories", "Shop");

            builder.Property(x => x.CategoryId).ValueGeneratedNever();

            builder.Property(c => c.Name).IsRequired()
                   .HasMaxLength(100);
            builder.Property(c => c.Slug).IsRequired()
                .HasMaxLength(120);
            builder.HasIndex(c => c.Slug).HasDatabaseName(" IX_Categories_Slug");
            builder.HasOne(c => c.ParentCategory)
                  .WithMany(c => c.ChildCategories)
                  .HasForeignKey(c => c.ParentCategoryId)
                  .OnDelete(DeleteBehavior.Restrict);
            //Use builder.Ignore() to exclude the InternalNotes property from the model
        }
    }
}
