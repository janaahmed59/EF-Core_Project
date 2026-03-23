using System;
using System.Collections.Generic;
using System.Text;

namespace ShopEasy.Models.Classes
{
    public class Payement
    {
        public int PayementId { get; set; }
        public int OrderId { get; set; }//fk
        public string Method { get; set; }
        public string Status { get; set; }
        public DateTime? PaidAt { get; set; }
        public decimal Amount { get; set; }

        public Order Order { get; set; }

    }
}
