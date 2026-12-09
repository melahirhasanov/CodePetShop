using Domain.Models;
using Repository.Repositories;
using Repository.Repositories.IRepositories;
using Service.Helpers.Constants;
using Service.Helpers.Exceptions;
using Service.Helpers.Extensions;
using Service.Services.IServices;

namespace Service.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepo;
        private readonly IProductsRepository _productRepo;

        public CategoryService()
        {
            _categoryRepo = new CategoryRepository();
            _productRepo = new ProductRepository();
        }

        public void CreateCategory(Category category)
        {
            if (category is null) throw new ArgumentNullException(nameof(category));

            category.Name = ValidateName(category.Name);
            _categoryRepo.Create(category);
        }

        public void UpdateCategory(int? categoryId, Category category)
        {
            if (category is null) throw new ArgumentNullException(nameof(category));

            var data = GetCategoryById(categoryId);
            data.Name = ValidateName(category.Name, data.Id);
            _categoryRepo.Update(data);
        }

        public string ValidateName(string? name, int? excludeId = null)
        {
            string validName = name.ToValidName();

            if (_categoryRepo.ExistsByName(validName, excludeId))
                throw new ValidationException(string.Format(ResponseMessage.CategoryAlreadyExists, validName));

            return validName;
        }

        public int CountProducts(int? categoryId)
        {
            var data = GetCategoryById(categoryId);
            return _productRepo.GetByCategoryId(data.Id).Count;
        }

        public void DeleteCategoryById(int? categoryId, bool deleteProducts = false)
        {
            var data = GetCategoryById(categoryId);

            var products = _productRepo.GetByCategoryId(data.Id);
            if (products.Count > 0)
            {
                if (!deleteProducts)
                    throw new CategoryHasProductsException(string.Format(ResponseMessage.CategoryHasProducts, products.Count));

                foreach (var product in products)
                    _productRepo.Delete(product);
            }

            _categoryRepo.Delete(data);
        }

        public Category GetCategoryById(int? categoryId)
        {
            if (categoryId is null)
                throw new ValidationException(ResponseMessage.IdCannotBeNull);

            var data = _categoryRepo.GetById(categoryId.Value);
            if (data is null)
                throw new NotFoundException(string.Format(ResponseMessage.CategoryNotFound, categoryId));

            return data;
        }

        public List<Category> SortCategoriesByName()
        {
            var result = _categoryRepo.SortByName();
            if (result.Count == 0)
                throw new NotFoundException(ResponseMessage.CategoryListEmpty);

            return result;
        }

        public List<Category> SearchCategoriesByName(string name)
        {
            if (name.IsEmpty()) throw new ValidationException(ResponseMessage.SearchTextCannotBeEmpty);

            var result = _categoryRepo.SearchByName(name);
            if (result.Count == 0)
                throw new NotFoundException(string.Format(ResponseMessage.CategorySearchNotFound, name.Trim()));

            return result;
        }

        public List<Category> GetAllCategories()
        {
            var result = _categoryRepo.GetAll();
            if (result.Count == 0)
                throw new NotFoundException(ResponseMessage.CategoryListEmpty);

            return result;
        }
    }
}
