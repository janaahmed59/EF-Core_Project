using System;
using System.Collections.Generic;
using System.Text;

namespace ShopEasy.Models.Classes
{
    public class CustomerProfile
    {
        public int CustomerProfileId { get; set; }
        public int CustomerId { get; set; }//fk
        public string Address { get; set; }
        public string City { get; set; }
        public string PostalCode { get; set; }
        public string NationalId { get; set; }
        public Customer Customer { get; set; }
    }
}
