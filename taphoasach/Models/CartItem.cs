using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace taphoasach.Models
{
    public class CartItem
    {
        public book Book { get; set; }
        public int Quantity { get; set; }
    }
}