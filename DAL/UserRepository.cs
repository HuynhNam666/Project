using Project.DAL.Entities;
using System.Linq;

namespace Project.DAL
{
    public class UserRepository
    {
        private readonly AppDbContext context = new AppDbContext();

        public User GetByPhone(string phone)
        {
            return context.Users.FirstOrDefault(u => u.Phone == phone);
        }

        public User Login(string phone, string password)
        {
            return context.Users.FirstOrDefault(u => u.Phone == phone && u.Password == password);
        }

        public bool Register(string username, string phone, string password)
        {
            // Kiểm tra số điện thoại đã tồn tại
            if (context.Users.Any(u => u.Phone == phone))
                return false;

            // Tạo mới user
            var user = new User
            {
                Username = username,
                Phone = phone,
                Password = password
            };

            context.Users.Add(user);
            context.SaveChanges();
            return true;
        }
    }
}
