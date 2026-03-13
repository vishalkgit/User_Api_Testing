using User_Api_Testing.Data;
using User_Api_Testing.Model;
using User_Api_Testing.Repository;

namespace User_Api_Testing.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _user;


        
        public UserService(IUserRepository user)
        {
            _user = user;
        }

        public User CreateUser(User user)
        {
            return _user.CreateUser(user);
        }

        public List<User> GetAllUser()
        {
            return _user.GetAllUser();
        }

        public User GetUserById(int id)
        {
            return _user.GetUserById(id);
        }
    }
}
