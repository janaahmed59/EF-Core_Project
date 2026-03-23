using Azure;
using Castle.Core.Resource;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.EntityFrameworkCore.Query.Internal;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Microsoft.Identity.Client;
using ShopEasy.Data;
using ShopEasy.Data.Configurations;
using ShopEasy.Helpers;
using ShopEasy.Models;
using ShopEasy.Models.Classes;
using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
namespace ShopEasy
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var context = new AppDbContext();

            //Data Seeding

            //var seeder = new DataSeeder(context);
            //seeder.Seed();
            //***************************************************************************************************
            // AddCustomerAndProfile();
            //*****************************************************************************************************************
            //string inputt = Console.ReadLine();
            //int CusId = int.Parse(inputt);
            //var customer = GetCustomerDetails(CusId);

            //Console.WriteLine($"Customer Name: {customer.FullName} | Address: {customer.CustomerProfile?.Address}");

            //foreach (var order in customer.Orders)
            //{
            //    Console.WriteLine($"Order ID: {order.OrderId}, Status: {order.Status}, Total: {order.TotalAmount}");
            //}

            //***********************************************************************************************************************
            //string InputID = Console.ReadLine();
            //string InputAddress = Console.ReadLine();
            //int cusId = int.Parse(InputID);
            //updateAdressProfile(cusId, InputAddress);
            //*******************************************************************************************************************
            // 
            //GetAllAvaillableProducts();

            //*************************************************************************************************************************************8

            //string ProducTName = Console.ReadLine();
            //string ProductCategory = Console.ReadLine();
            //FilterProductsWithNameOrCategory(ProducTName, ProductCategory);
            //***************************************************************************************************************************************
            //string inputt = Console.ReadLine();
            //int productID = int.Parse(inputt);
            //CountAndAverageRating(productID);
            //************************************************************************************************************
            // as a manager see the best-5 rated product

            // GetThe5RatedProducts();
            //***********************************************************************************************
            //var CreateNewOrder = context.Orders.Include(o => o.OrderItems)
            //                                        .ThenInclude(p => p.Product)
            //                                   .Include(p => p.Payement);
            // Pending

            //***************************************************************************************************************************************
            //string inputt = Console.ReadLine();
            //int Customerid = int.Parse(inputt);

            //GetallCurrentOrders(Customerid);

            //***************************************************************************************************************************
            //string inputt = Console.ReadLine();
            //int orderId = int.Parse(inputt);
            //CancelThePendingOrder(orderId);
            //context.SaveChanges();

            //******************************************************************************************************
            // SeeTotalRevenue();
            //******************************************************************************************************
            //var PendingOrders = context.Orders.FromSqlRaw("Exec FixedGetPendingOrders1").ToList();
            //*****************************************************************************************************
            //string code = Console.ReadLine();
            //string inputt1 = Console.ReadLine();
            //int orderid = int.Parse(inputt1);
            //ApplyingDiscounCode(orderid, code);
            //context.SaveChanges();

            //************************************************************************************************

            //Console.WriteLine(DeleteAllExpiredDiscounts());

            //**********************************************************************************
            //Exc Message
            Lazy_LoadProdctReviews();
            //*************************************************************
            //OutPut does not Containing Review
            //string inputt1 = Console.ReadLine();
            //int Cid = int.Parse(inputt1);
            //LoadCustomerDataUsingSplitQueries(Cid);
            //**************************************************************************************
            //CustomersWithNoOrders();
            //************************************************************************************************
            //ProductsRankedByTotalQuantitySold();
        }
        public static void AddCustomerAndProfile()
        {
            var context = new AppDbContext();

            var Customer = new Customer
            {
                FullName = "mahmoud Ali",
                Email = "mahmoud465@gmail.com",
                PhoneNumber = "01238269395",
                CustomerProfile = new CustomerProfile
                {
                    Address = "sharkiaeufnenrvrv",
                    City = "Sharkia",
                    PostalCode = "Mfrj34nrf",
                    NationalId = "3326171966492",
                }
            };
            context.Customers.Add(Customer);
            context.SaveChanges();
        }

        public static Customer GetCustomerDetails(int customerId)
        {
            var context = new AppDbContext();

            var PersonalDetails = context.Customers.Include(c => c.CustomerProfile)
                                                   .Include(c => c.Orders)
                                                   .SingleOrDefault(c => c.CustomerId == customerId);

            if (PersonalDetails == null)
            {
                Console.WriteLine($"Customer with ID: {customerId} not found.");
               // throw new Exception($"Customer with ID: {customerId} not found.");
            }
            return PersonalDetails;
        }

        public static void updateAdressProfile(int customerId, string NewAddress)
        {
            var context = new AppDbContext();
            var res = context.Customers.SingleOrDefault(c => c.CustomerId == customerId);

            if(res == null)
            {
                Console.WriteLine($"Customer with ID: {customerId} not found.");
                throw new Exception($"Customer with ID: {customerId} not found.");
                return;
            }
            context.Entry(res).Reference(c => c.CustomerProfile).Load();
            res.CustomerProfile.Address = NewAddress;

            Console.WriteLine("Address Updated");
        }
        public static void GetAllAvaillableProducts()
        {
            var context = new AppDbContext();

            var res = context.Products.Include(c => c.Category)
                                      .Select(c => new
                                      {
                                          Name = c.Name,
                                          Price = c.Price,
                                          CategoryName = c.Category.Name
                                      })
                                      .OrderBy(c => c.Price)
                                      .AsNoTracking();
            if (res.Any())
            {
                foreach (var item in res)
                {
                    Console.WriteLine($"NAME: {item.Name} - PRICE: {item.Price} - CATEGORY: {item.CategoryName}");
                }
            }
            else
            {
                Console.WriteLine("No Proudcts");
            }
        }
        public static void FilterProductsWithNameOrCategory(string ProductName,string ProductCategory)
        {
            var context = new AppDbContext();
            var product = context.Products.Where(p => p.Name.ToLower().Contains(ProductName) || p.Category.Name.ToLower().Contains(ProductCategory))
                            .Select(c => new
                            {
                                Name = $"Product {c.Name} is Found"
                            });
            if (product.Any())
            {
                foreach (var item in product)
                {
                    Console.WriteLine(item.Name );
                }
            }
            else
            {
                Console.WriteLine("Product IS Not Found");

            }

        }

        public static void CountAndAverageRating(int ProductId)
        {
            var context = new AppDbContext();
            var ProductDetails = context.Products.Include(pt => pt.ProductTags)
                                                 .ThenInclude(t => t.Tag)
                                                 .Include(r => r.Reviews)
                                                 .SingleOrDefault(p => p.ProductId == ProductId);
            if (ProductDetails == null)
            {
               // throw new Exception($"Product {ProductId} IS NOT FOUND");
               Console.WriteLine($"Product {ProductId} IS NOT FOUND");
                return;
            }
            var AvgRating = context.Reviews
                .Where(r => r.ProductId == ProductId)
                .Select(r => (double?)r.Rating)
                .Average(); 
            var CountReviews = context.Reviews.Where(p => p.ProductId == ProductId).Count();

            Console.WriteLine(ProductDetails.Name);
            Console.WriteLine("TAGS:");
            foreach (var item in ProductDetails.ProductTags)
            {
                Console.WriteLine(item.Tag.Name);
            }
            Console.WriteLine($"Avgerage_Rating: {AvgRating}, CountOfReveiws: {CountReviews}");

        }

        public static void GetThe5RatedProducts()
        {
            var context = new AppDbContext();
            var Ratedproduct = context.Reviews.GroupBy(p => new { p.ProductId, p.Product.Name })
                                       .Select(p => new
                                       {
                                           ProductName = p.Key.Name,
                                           AvgRating = p.Average(r => r.Rating)
                                       }).OrderByDescending(p => p.AvgRating)
                                       .Take(5);
            foreach (var item in Ratedproduct)
            {
                Console.WriteLine($"Poduct_Name: {item.ProductName}  -  Average_Rating: {item.AvgRating}");
            }
        }

        public static void GetallCurrentOrders(int Customerid)
        {
            var context = new AppDbContext();
            var SeeOrder = context.Orders.Where(o => o.CustomerId == Customerid)
                                 .Include(o => o.OrderItems).Include(o => o.Payement)
                                 .OrderByDescending(o => o.PlacedAt);

            foreach (var item in SeeOrder)
            {
                Console.WriteLine($"OrderId: {item.OrderId} - Order Status: {item.Status} ");
                foreach (var item1 in item.OrderItems)
                {
                    Console.WriteLine($"orderitems: {item1.OrderItemId} , quantity: {item1.Quantity}");
                }
            }
        }

        public static void CancelThePendingOrder(int orderId)
        {
            var context = new AppDbContext();
            var Cancel = context.Orders.Where(o => o.Status == "Pending")
                           .Include(o => o.OrderItems)
                           .ThenInclude(p => p.Product)
                           .Include(p => p.Payement)
                           .SingleOrDefault(o => o.OrderId == orderId);
            Cancel.Status = "Cancelled";
            Cancel.Payement.Status = "Refuned";
            foreach (var item in Cancel.OrderItems)
            {
                item.Product.StockQuantity += item.Quantity;
            }
            Console.WriteLine($"Order {orderId} is Cancelled");
            context.SaveChanges();

        }

        public static void SeeTotalRevenue()
        {
            var context = new AppDbContext();
            var Revenue = context.Orders.Where(o => o.PlacedAt.HasValue && o.Status == "Delivered")
                                       .GroupBy(c => c.PlacedAt.Value.Month)
                                       .Select(c => new
                                       {
                                           Month = c.Key,
                                           TotalAmount = c.Sum(c => c.TotalAmount)
                                       });

            foreach (var item in Revenue)
            {
                Console.WriteLine($"Month: {item.Month}  -  Amount: {item.TotalAmount}");
            }

        }
    
        public static void ApplyingDiscounCode(int OrderId, string Code)
        {
            var context = new AppDbContext();
            var order = context.Orders.SingleOrDefault(o => o.OrderId == OrderId);
            var discont = context.Discounts.SingleOrDefault(c => c.Code == Code);
            if (!discont.IsActive) Console.WriteLine("Desount code Is Not Active");
            if (discont.ExpiresAt.HasValue) Console.WriteLine("Desount code Is Expired");
            if (discont.CurrentUses > discont.MaxUses) Console.WriteLine("You have Reached the Maximum Uses of This Code");

            discont.CurrentUses += 1;
            var Sales = discont.Percentage / 100m;
            var TotalNow = order.TotalAmount - (order.TotalAmount * Sales);

            Console.WriteLine(discont.CurrentUses);
            Console.WriteLine(Sales);
            Console.WriteLine(TotalNow);

        }
        
        public static int DeleteAllExpiredDiscounts()
        {
            var context = new AppDbContext();
            var DeletedDiscount = context.Discounts
                                         .Where(c => c.ExpiresAt <  DateTime.UtcNow  || !c.IsActive)
                                         .ExecuteDeleteAsync().GetAwaiter().GetResult();
            //context.SaveChanges();
            return DeletedDiscount;
        }
    
        public static void Lazy_LoadProdctReviews()
        {
            var context = new AppDbContext();
            var product = context.Products.FirstOrDefault();
            Console.WriteLine("Product is Loaded");

            foreach (var item in product.Reviews)
            {
                Console.WriteLine(item.Comment);
            }
        }
    
        public static void LoadCustomerDataUsingSplitQueries(int customerid)
        {
            var context = new AppDbContext();
            var customer = context.Customers.Include(c => c.Orders)
                                           .ThenInclude(o => o.OrderItems)
                                           .Include(c => c.Reviews)
                                           .AsSplitQuery()
                                           .SingleOrDefault(c => c.CustomerId == customerid);
            if (customer == null)
            {
                Console.WriteLine("Customer not found");
                return;
            }
            Console.WriteLine($"Customer Name: {customer.FullName}");
            Console.WriteLine($"Orders:");

            foreach (var item in customer.Orders)
            {
                Console.WriteLine($"Id: {item.OrderId} - PlacedAt {item.PlacedAt} - {item.OrderItems.Count()}");
                foreach (var item1 in item.OrderItems)
                {
                    Console.WriteLine($"  Item: {item1.OrderItemId} - Quantity: {item1.Quantity}");
                }
            }
            Console.WriteLine($"Reviews: {customer.Reviews.Count}");
            foreach (var item in customer.Reviews)
            {
                Console.WriteLine($"{item.CustomerId}");
                Console.WriteLine($"Rating:{item.Rating} - Comment: {item.Comment}");
            }
        }
        public static void CustomersWithNoOrders()
        {
            var context = new AppDbContext();
            var Customers_WithNoOrders = context.Customers
                                         .GroupJoin(
                                               context.Orders,
                                               C => C.CustomerId,
                                               O => O.CustomerId,
                                               (c, o) => new { c, o }
                                         ).Where(x => !x.o.Any())
                                         .Select(x => new
                                         {
                                             FullName = x.c.FullName,
                                             Email = x.c.Email
                                         });

            foreach (var item in Customers_WithNoOrders)
            {
                Console.WriteLine($"{item.FullName}  -  {item.Email}");
            }
        }
    
        public static void ProductsRankedByTotalQuantitySold()
        {
            var context = new AppDbContext();
            var ProducAndOrderItems = context.Products
                                           .Join(context.OrderItems,
                                            product => product.ProductId,
                                            Oitem => Oitem.ProductId,
                                            (p, o) => new
                                            {
                                                Pid = p.ProductId,
                                                pName = p.Name,
                                                orderQ = o.Quantity
                                            }
                                           ).GroupBy(c => new { c.Pid, c.pName })
                                           .Select(c => new
                                           {
                                               ProductName = c.Key.pName,
                                               TotalSold = c.Sum(x => x.orderQ)
                                           }).OrderByDescending(o => o.TotalSold);
            foreach (var item in ProducAndOrderItems)
            {
                Console.WriteLine($"Product: {item.ProductName} - Total_Sold: {item.TotalSold}");   
            }
        }
    }

}
