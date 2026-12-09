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
        private readonly ICategoryRepository _categoryRepo;

        public ProductService()
        {
            _productRepo = new ProductRepository();
            _categoryService = new CategoryService();
            _categoryRepo = new CategoryRepository();
        }

        public void CreateProduct(Product product, int? categoryId)
        {
            ValidateNumbers(product);
            string name = ValidateName(product.Name, categoryId);
            var category = _categoryService.GetCategoryById(categoryId);

            product.Name = name;
            product.Category = category;
            _productRepo.Create(product);
        }

        public void UpdateProduct(int? productId, Product product, int? categoryId)
        {
            ValidateNumbers(product);
            var data = GetProductById(productId);
            string name = ValidateName(product.Name, categoryId, data.Id);
            var category = _categoryService.GetCategoryById(categoryId);

            data.Name = name;
            data.Count = product.Count;
            data.Price = product.Price;
            data.Category = category;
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
                throw new ValidationException(ResponseMessage.IdCannotBeNull);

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

            if (!_categoryRepo.ExistsByName(categoryName))
                throw new NotFoundException(string.Format(ResponseMessage.CategoryNameNotFound, categoryName.Trim()));

            var result = _productRepo.GetByCategoryName(categoryName);
            if (result.Count == 0)
                throw new NotFoundException(string.Format(ResponseMessage.ProductFilterNotFound, categoryName.Trim()));

            return result;
        }

        public List<Product> SortProductsByPrice()
        {
            var result = _productRepo.SortByPrice();
            if (result.Count == 0)
                throw new NotFoundException(ResponseMessage.ProductListEmpty);

            return result;
        }

        public List<Product> GetAllProducts()
        {
            var result = _productRepo.GetAll();
            if (result.Count == 0)
                throw new NotFoundException(ResponseMessage.ProductListEmpty);

            return result;
        }

        public string ValidateName(string? name, int? categoryId, int? excludeId = null)
        {
            string validName = name.ToValidName();
            var category = _categoryService.GetCategoryById(categoryId);

            if (_productRepo.ExistsInCategory(validName, category.Id, excludeId))
                throw new ValidationException(string.Format(ResponseMessage.ProductAlreadyExists, validName));

            return validName;
        }

        private static void ValidateNumbers(Product product)
        {
            if (product is null) throw new ArgumentNullException(nameof(product));

            if (product.Count < 0) throw new ValidationException(ResponseMessage.CountCannotBeNegative);
            if (product.Price <= 0) throw new ValidationException(ResponseMessage.PriceMustBePositive);
            if (decimal.Round(product.Price, 2) != product.Price)
                throw new ValidationException(ResponseMessage.PriceInvalidDecimals);
        }
    }
}
