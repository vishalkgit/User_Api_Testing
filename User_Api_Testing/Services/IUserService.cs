using User_Api_Testing.Model;

namespace User_Api_Testing.Services
{
    public interface IUserService
    {

       List<User> GetAllUser();

        User CreateUser(User user);


        User GetUserById(int id);

    }
}
