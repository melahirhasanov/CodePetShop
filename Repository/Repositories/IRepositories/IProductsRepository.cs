using Domain.Models;

namespace Repository.Repositories.IRepositories
{
    public interface IProductsRepository : IBaseRepository<Product>
    {
        List<Product> SearchByName(string text);

        List<Product> GetByCategoryName(string categoryName);

        List<Product> GetByCategoryId(int categoryId);

        List<Product> SortByPrice();
        bool ExistsInCategory(string name, int categoryId, int? excludeId = null);

    }
}
