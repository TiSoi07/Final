using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebApplication1.Models
{
    public class CartItemViewModel
    {
        public int cart_item_id { get; set; }
        public Product Product { get; set; }
        public int quantity { get; set; }
    }
}
