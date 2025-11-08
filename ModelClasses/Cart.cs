using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModelClasses
{
  public class Cart
    {
        public List<CartItem> Items { get; set; } = new List<CartItem>();
        public decimal Total
        {
            get { return Items.Sum(i => i.Price * i.Quantity); }
        }

    }
}
