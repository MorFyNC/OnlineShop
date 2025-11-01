using OnlineShop.Services;
using System.Linq;

namespace OnlineShop.Data
{
    public partial class Product
    {
        public override string ToString()
        {
            return Name;
        }

        public double GetRating => DbService.GetReviews().Where(x => x.ProductId == Id).Average(x => x.Rating) ?? 0;
        public bool CanRate => !Reviews.Any(x => x.User == UserService.CurrentUser);
        public int CartQuantity => CartItems.FirstOrDefault(x => x.UserId == UserService.CurrentUser!.Id)?.Quantity ?? 0;
        public int ReviewsQuantity => Reviews.Count;
    }
}
