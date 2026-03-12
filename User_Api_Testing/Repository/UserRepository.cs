using Microsoft.AspNetCore.Http.HttpResults;
using User_Api_Testing.Data;
using User_Api_Testing.Model;

namespace User_Api_Testing.Repository
{
    

    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDBContext _context;

        public UserRepository(ApplicationDBContext context)
        {
            _context = context;
        }

        public User CreateUser(User user)
        {
            _context.Add(user);
            _context.SaveChanges();
            return user;
        }

        public List<User> GetAllUser()
        {
            var res = _context.users.ToList();
            if (res == null)
                throw new Exception("No data found");
            return res;
        }

        public User GetUserById(int id)
        {
            return _context.users.FirstOrDefault(x => x.UserId == id);
            
        }
    }
}
