using Domain.Models;
using Repository.Data;
using Repository.Helpers;
using Repository.Repositories.IRepositories;

namespace Repository.Repositories
{
    public class ProductRepository : BaseRepository<Product>, IProductsRepository
    {
        public ProductRepository() : base(new AppDbContext<Product>())
        {
        }

        public List<Product> SearchByName(string text)
        {
            return GetAll()
                .Where(p => p.Name.ContainsText(text))
                .ToList();
        }

        public List<Product> GetByCategoryName(string categoryName)
        {
            return GetAll()
                .Where(p => p.Category.Name.EqualsText(categoryName))
                .ToList();
        }

        public List<Product> GetByCategoryId(int categoryId)
        {
            return GetAll()
                .Where(p => p.Category.Id == categoryId)
                .ToList();
        }

        public List<Product> SortByPrice()
        {
            return GetAll()
                .OrderBy(p => p.Price)
                .ToList();
        }
    }
}
