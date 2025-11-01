using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShop.Data
{
    public partial class CartItem
    {
        public decimal CalculateSum => Product.Price * Quantity;
    }
}
