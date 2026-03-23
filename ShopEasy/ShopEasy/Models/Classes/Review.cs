using System;
using System.Collections.Generic;
using System.Text;

namespace ShopEasy.Models.Classes
{
    public class Review
    {
        public int ReviewId { get; set; }
        public int ProductId { get; set; }
        public int CustomerId { get; set; }
        public int Rating { get; set; }
        public string Comment { get; set; }
        public DateTime? CreatedAt { get; set; }
        public virtual Product Product { get; set; }
        //public  Product Product { get; set; }

        public Customer Customer { get; set; }


    }
}
