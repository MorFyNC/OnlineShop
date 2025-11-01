using Microsoft.EntityFrameworkCore;
using OnlineShop.Data;
using System;
using System.Collections.Generic;
using System.Linq;

namespace OnlineShop.Services
{
    public static class DbService
    {
        private static readonly ShopDbContext _context = new();

        #region Users

        public static List<User> GetUsers()
        {
            return TryCatchWrapper(() =>
            {
                return _context.Users
                    .Include(x => x.CartItems)
                    .Include(x => x.Orders)
                    .Include(x => x.Reviews).ToList();
            });
        }

        public static User Login(string login, string password)
        {
            return TryCatchWrapper(() =>
            {
                var existing = GetUsers()
                    .FirstOrDefault(x => x.Login.Trim().ToLower() == login.Trim().ToLower());
                if (existing == null)
                {
                    ErrorMessageService.ShowError("Пользователя с данным логином не существует");
                    return null!;
                }
                if (existing.Password != password)
                {
                    ErrorMessageService.ShowError("Неверный пароль");
                    return null!;
                }

                return existing;
            });
        }

        public static User Register(User user)
        {
            return TryCatchWrapper(() =>
            {
                var existing = GetUsers()
                    .FirstOrDefault(x => x.Login.Trim().ToLower() == user.Login.Trim().ToLower());
                if (existing != null)
                {
                    ErrorMessageService.ShowError("Пользователь с данным логином уже существует");
                    return null!;
                }

                _context.Users.Add(user);
                _context.SaveChanges();

                return user!;
            });
        }

        public static void AddUser(User user)
        {
            TryCatchWrapper(() =>
            {
                _context.Users.Add(user);
                _context.SaveChanges();
            });
        }

        public static void UpdateUser(User user)
        {
            TryCatchWrapper(() =>
            {
                _context.Users.Update(user);
                _context.SaveChanges();
            });
        }

        public static void DeleteUser(User user)
        {
            TryCatchWrapper(() =>
            {
                _context.CartItems.RemoveRange(user.CartItems);
                _context.Reviews.RemoveRange(user.Reviews);
                _context.Orders.RemoveRange(user.Orders);
                _context.Users.Remove(user);
                _context.SaveChanges();
            });
        }

        #endregion

        #region Products

        public static List<Product> GetProducts()
        {
            return TryCatchWrapper(() =>
            {
                return _context.Products.Include(x => x.Reviews).Include(x => x.Category).Include(x => x.CartItems).ToList();
            });
        }

        public static void AddProduct(Product product)
        {
            TryCatchWrapper(() =>
            {
                _context.Products.Add(product);
                _context.SaveChanges();
            });
        }

        public static void UpdateProduct(Product product)
        {
            TryCatchWrapper(() =>
            {
                _context.Products.Update(product);
                _context.SaveChanges();
            });
        }

        public static void DeleteProduct(Product product)
        {
            TryCatchWrapper(() =>
            {
                _context.CartItems.RemoveRange(product.CartItems);
                _context.OrderItems.RemoveRange(product.OrderItems);
                _context.Reviews.RemoveRange(_context.Reviews);
                _context.Products.Remove(product);
                _context.SaveChanges();
            });
        }

        #endregion

        #region Cart

        public static List<CartItem> GetCart()
        {
            return TryCatchWrapper(() =>
            {
                return _context.CartItems.Where(x => x.UserId == UserService.CurrentUser!.Id).Include(x => x.Product).Include(x => x.User).ToList();
            });
        }

        public static void AddToCart(Product product)
        {
            TryCatchWrapper(() =>
            {
                var existing = _context.CartItems.FirstOrDefault(x => x.ProductId == product.Id && x.UserId == UserService.CurrentUser!.Id);
                if (existing != null)
                {
                    existing.Quantity++;
                    _context.CartItems.Update(existing);
                }
                else
                {
                    _context.CartItems.Add(new CartItem()
                    {
                        ProductId = product.Id,
                        UserId = UserService.CurrentUser!.Id,
                        Quantity = 1,
                    });
                }
                _context.SaveChanges();
            });
        }

        public static void RemoveFromCart(CartItem cartItem)
        {
            TryCatchWrapper(() =>
            {
                if (cartItem.Quantity > 1) cartItem.Quantity--;
                else _context.Remove(cartItem);
                _context.SaveChanges();
            });
        }

        public static void DeleteFromCart(CartItem cartItem)
        {
            TryCatchWrapper(() =>
            {
                _context.CartItems.Remove(cartItem);
                _context.SaveChanges();
            });
        }

        #endregion

        #region Reviews

        public static List<Review> GetReviews()
        {
            return TryCatchWrapper(() =>
            {
                return _context.Reviews.Include(x => x.Product).Include(x => x.User).ToList();
            });
        }

        public static void AddReview(Review review)
        {
            TryCatchWrapper(() =>
            {
                _context.Reviews.Add(review);
                _context.SaveChanges();
            });
        }

        public static void UpdateReview(Review review)
        {
            TryCatchWrapper(() =>
            {
                _context.Reviews.Update(review);
                _context.SaveChanges();
            });
        }

        public static void DeleteReview(Review review)
        {
            TryCatchWrapper(() =>
            {
                _context.Reviews.Remove(review);
                _context.SaveChanges();
            });
        }

        #endregion

        #region TryCatchWrapper
        private static T TryCatchWrapper<T>(Func<T> func)
        {
            try
            {
                return func();
            }
            catch (Exception ex)
            {
                ErrorMessageService.ShowError(ex.Message);
                return default!;
            }
        }

        private static void TryCatchWrapper(Action func)
        {
            try
            {
                func();
            }
            catch (Exception ex)
            {
                ErrorMessageService.ShowError(ex.Message);
            }
        }
        #endregion

        #region Additional

        public static List<Category> GetCategories()
        {
            return TryCatchWrapper(() =>
            {
                return _context.Categories.ToList();
            });
        }

        public static List<PaymentMethod> GetPaymentMethods()
        {
            return TryCatchWrapper(() =>
            {
                return _context.PaymentMethods.ToList();
            });
        }

        #endregion

        #region Orders

        public static List<Order> GetOrders()
        {
            return TryCatchWrapper(() =>
            {
                return _context.Orders.Include(x => x.OrderItems).Include(x => x.Payments).Include(x => x.User).ToList();
            });
        }

        public static void AddOrder(Order order, List<OrderItem> items, Payment payment)
        {
            TryCatchWrapper(() =>
            {
                _context.Orders.Add(order);
                _context.SaveChanges();
                items.ForEach(x => x.OrderId = order.Id);
                _context.OrderItems.AddRange(items);
                payment.OrderId = order.Id;
                _context.Payments.Add(payment);
                _context.CartItems.RemoveRange(UserService.CurrentUser!.CartItems);
                _context.SaveChanges();
            });
        }

        #endregion
    }
}
