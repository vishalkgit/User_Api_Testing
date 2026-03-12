using User_Api_Testing.Data;
using User_Api_Testing.Model;

namespace User_Api_Testing.Repository
{
    public class ProductRepository : IProductrepository
    {
        private readonly ApplicationDBContext _context;

        public ProductRepository(ApplicationDBContext context)
        {
            _context = context;
        }


        public List<Product> GetProducts()
        {
            return Enumerable.Range(1, 100)
                .Select(i => new Product
                {
                    ProductId = i,
                    ProductName = $"Product_{i}",
                    Price = i * 10
                }).ToList();
        }
    }
}
