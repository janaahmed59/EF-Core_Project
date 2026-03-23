using Microsoft.EntityFrameworkCore;
using ShopEasy.Data;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace ShopEasy.Helpers
{
    public class DataSeeder
    {
        private readonly AppDbContext  Context;
        public DataSeeder(AppDbContext context)
        {
            Context = context;
        }
        private void SeedEntity<T>(DbSet<T> dbset, string path) where T : class
        {
            if (dbset.Any()) return;
            var data  = JsonServices.LoadData<T>(path);
            dbset.AddRange(data);
            Context.SaveChanges();
        }
        public void Seed()
        {
            using var transaction = Context.Database.BeginTransaction();
            SeedEntity(Context.Categories, "Models/JsonData/categories.json");
            SeedEntity(Context.Customers, "Models/JsonData/customers.json");
            SeedEntity(Context.CustomerProfiles, "Models/JsonData/customerProfiles.json");
            SeedEntity(Context.Orders, "Models/JsonData/orders.json");
            SeedEntity(Context.Products, "Models/JsonData/products.json");
            SeedEntity(Context.OrderItems, "Models/JsonData/orderitems.json");
            SeedEntity(Context.Payements, "Models/JsonData/payments.json");
            SeedEntity(Context.Tags, "Models/JsonData/tags.json");
            SeedEntity(Context.ProductTags, "Models/JsonData/productTags.json");
            SeedEntity(Context.Reviews, "Models/JsonData/reviews.json");
            SeedEntity(Context.Discounts, "Models/JsonData/discounts.json");

            transaction.Commit();
        }
    }
}
