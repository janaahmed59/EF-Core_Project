using System;
using System.Collections.Generic;
using System.Text;

namespace ShopEasy.Models.Classes
{
    public class Order
    {
        public int OrderId { get; set; }
        public int CustomerId { get; set; }//fk
        public string Status { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime? PlacedAt { get; set; }
        public DateTime? ShippedAt { get; set; }
        public Customer Customer { get; set; }
        public List<OrderItem> OrderItems { get; set; }
        public Payement Payement { get; set; }

    }
}
