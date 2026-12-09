using Domain.Models;

namespace Service.Services.IServices
{
    public interface IProductService
    {
        void CreateProduct(Product product, int? categoryId);
        void UpdateProduct(int? productId, Product product, int? categoryId);
        void DeleteProductById(int? productId);
        Product GetProductById(int? productId);
        List<Product> SearchProductsByName(string name);
        List<Product> FilterProductsByCategoryName(string categoryName);
        List<Product> SortProductsByPrice();
        List<Product> GetAllProducts();
        string ValidateName(string? name, int? categoryId, int? excludeId = null);
    }
}
