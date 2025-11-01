using OnlineShop.Data;

namespace OnlineShop.Services
{
    public static class UserService
    {
        public static User? CurrentUser { get; private set; }

        public static bool TryLogin(string login, string password)
        {
            var user = DbService.Login(login, password);
            if (user != null)
            {
                CurrentUser = user;
                return true;
            }
            return false;
        }

        public static void Logout()
        {
            CurrentUser = null;
        }

        public static bool TryRegister(string login, string password, string fullname)
        {
            var newUser = new User()
            {
                Login = login,
                Password = password,
                Fullname = fullname
            };

            var user = DbService.Register(newUser);

            if (user != null)
            {
                CurrentUser = user;
                return true;
            }
            return false;
        }
    }
}
