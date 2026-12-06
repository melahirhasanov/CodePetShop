using Domain.Models;
using Repository.Repositories;
using Repository.Repositories.IRepositories;
using Service.Helpers.Constants;
using Service.Helpers.Exceptions;
using Service.Helpers.Extensions;
using Service.Services.IServices;

namespace Service.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductsRepository _productRepo;
        private readonly ICategoryService _categoryService;

        public ProductService()
        {
            _productRepo = new ProductRepository();
            _categoryService = new CategoryService();
        }

        public void CreateProduct(Product product, int? categoryId)
        {
            Validate(product);

            product.Name = product.Name.Trim();
            product.Category = _categoryService.GetCategoryById(categoryId); // tapılmasa NotFoundException
            _productRepo.Create(product);
        }

        public void UpdateProduct(int? productId, Product product, int? categoryId)
        {
            Validate(product);

            var data = GetProductById(productId);
            var category = _categoryService.GetCategoryById(categoryId);

            data.Name = product.Name.Trim();
            data.Count = product.Count;
            data.Price = product.Price;
            data.Category = category;   // CreatedDate dəyişmir
            _productRepo.Update(data);
        }

        public void DeleteProductById(int? productId)
        {
            var data = GetProductById(productId);
            _productRepo.Delete(data);
        }

        public Product GetProductById(int? productId)
        {
            if (productId is null)
                throw new ArgumentNullException(nameof(productId), ResponseMessage.IdCannotBeNull);

            var data = _productRepo.GetById(productId.Value);
            if (data is null)
                throw new NotFoundException(string.Format(ResponseMessage.ProductNotFound, productId));

            return data;
        }

        public List<Product> SearchProductsByName(string name)
        {
            if (name.IsEmpty()) throw new ValidationException(ResponseMessage.SearchTextCannotBeEmpty);

            var result = _productRepo.SearchByName(name);
            if (result.Count == 0)
                throw new NotFoundException(string.Format(ResponseMessage.ProductSearchNotFound, name.Trim()));

            return result;
        }

        public List<Product> FilterProductsByCategoryName(string categoryName)
        {
            if (categoryName.IsEmpty()) throw new ValidationException(ResponseMessage.SearchTextCannotBeEmpty);

            var result = _productRepo.GetByCategoryName(categoryName);
            if (result.Count == 0)
                throw new NotFoundException(string.Format(ResponseMessage.ProductFilterNotFound, categoryName.Trim()));

            return result;
        }

        public List<Product> SortProductsByPrice()
        {
            GetAllProducts(); // siyahı boşdursa NotFoundException
            return _productRepo.SortByPrice();
        }

        public List<Product> GetAllProducts()
        {
            var result = _productRepo.GetAll();
            if (result.Count == 0)
                throw new NotFoundException(ResponseMessage.ProductListEmpty);

            return result;
        }

        private static void Validate(Product product)
        {
            if (product is null) throw new ArgumentNullException(nameof(product));
            if (product.Name.IsEmpty()) throw new ValidationException(ResponseMessage.NameCannotBeEmpty);
            if (product.Count < 0) throw new ValidationException(ResponseMessage.CountCannotBeNegative);
            if (product.Price < 0) throw new ValidationException(ResponseMessage.PriceCannotBeNegative);
        }
    }
}
