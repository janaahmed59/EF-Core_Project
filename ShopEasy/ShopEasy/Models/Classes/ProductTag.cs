using System;
using System.Collections.Generic;
using System.Text;

namespace ShopEasy.Models.Classes
{
    public class ProductTag
    {
        public int ProductId { get; set; } // fk form profuct
        public int TagId { get; set; } // fk from Tag
        public Product Product { get; set; }
        public Tag Tag { get; set; }
    }
}
