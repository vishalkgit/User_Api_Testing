using Microsoft.EntityFrameworkCore;
using User_Api_Testing.Model;

namespace User_Api_Testing.Data
{
    public class ApplicationDBContext:DbContext
    {

        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> op):base(op)
        {
            
        }

        public DbSet<User> users { get; set; }

        public DbSet<Product> products { get; set; }

    }
}
