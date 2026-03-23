using System;
using System.Collections.Generic;
using System.Text;

namespace ShopEasy.Models.Classes
{
    public class Category
    {
        public int CategoryId {  get; set; }
        public string Name { get;set; }
        public string? Description { get; set; }
        public string Slug { get; set; }
        public int? ParentCategoryId { get; set; } // (self ref)
        public Category ParentCategory { get; set; }
        public List<Category> ChildCategories {  get; set; }
        public List<Product> Products { get; set; }
        
    }
}
