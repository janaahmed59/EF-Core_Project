using System;
using System.Collections.Generic;
using System.Text;

namespace ShopEasy.Models.Classes
{
    public class OrderItem
    {
        public int OrderItemId { get; set; }
        public int OrderId { get; set; }//fk
        public int ProductId { get; set; }//fk
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public Product Product { get; set; }
        public Order Order { get; set; }
    }
}
