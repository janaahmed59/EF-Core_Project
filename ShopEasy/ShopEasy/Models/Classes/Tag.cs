using System;
using System.Collections.Generic;
using System.Text;

namespace ShopEasy.Models.Classes
{
    public class Tag
    {
        public int TagId { get; set; }
        public string Name { get; set; }
        public List<ProductTag> ProductTags { get; set; }
        //public List<Product> Products { get; set; } skip Navigaton

    }
}
