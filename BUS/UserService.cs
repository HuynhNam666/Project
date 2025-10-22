using Project.DAL;
using Project.DAL.Entities;

namespace Project.BUS
{
    public class UserService
    {
        private readonly UserRepository userRepository = new UserRepository();

        public User Login(string phone, string password)
        {
            return userRepository.Login(phone, password);
        }

        public bool Register(string username, string phone, string password)
        {
            return userRepository.Register(username, phone, password);
        }
    }
}
