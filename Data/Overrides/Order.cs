using System.Linq;

namespace OnlineShop.Data
{
    public partial class Order
    {
        public int ItemsQuantity => OrderItems.Sum(x => x.Quantity);
    }
}
