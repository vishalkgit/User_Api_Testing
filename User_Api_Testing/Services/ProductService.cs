using User_Api_Testing.Model;
using User_Api_Testing.Repository;

namespace User_Api_Testing.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductrepository _repo;

        public ProductService(IProductrepository repo)
        {
            _repo = repo;   
        }
        public List<Product> GetProducts()
        {
            return _repo.GetProducts();
        }
    }
}
