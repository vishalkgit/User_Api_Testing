using User_Api_Testing.Model;

namespace User_Api_Testing.Repository
{
    public interface IUserRepository
    {

        List<User> GetAllUser();

        User CreateUser(User user);


        User GetUserById(int id);
    }
}
