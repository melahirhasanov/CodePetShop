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
            if (category.Name.IsEmpty()) throw new ValidationException(ResponseMessage.NameCannotBeEmpty);

            category.Name = category.Name.Trim();
            _categoryRepo.Create(category);
        }

        public void UpdateCategory(int? categoryId, Category category)
        {
            if (category is null) throw new ArgumentNullException(nameof(category));
            if (category.Name.IsEmpty()) throw new ValidationException(ResponseMessage.NameCannotBeEmpty);

            var data = GetCategoryById(categoryId);
            data.Name = category.Name.Trim();   // CreatedDate dəyişmir
            _categoryRepo.Update(data);
        }

        public void DeleteCategoryById(int? categoryId)
        {
            var data = GetCategoryById(categoryId);

            var products = _productRepo.GetByCategoryId(data.Id);
            if (products.Count > 0)
                throw new CategoryHasProductsException(string.Format(ResponseMessage.CategoryHasProducts, products.Count));

            _categoryRepo.Delete(data);
        }

        public Category GetCategoryById(int? categoryId)
        {
            if (categoryId is null)
                throw new ArgumentNullException(nameof(categoryId), ResponseMessage.IdCannotBeNull);

            var data = _categoryRepo.GetById(categoryId.Value);
            if (data is null)
                throw new NotFoundException(string.Format(ResponseMessage.CategoryNotFound, categoryId));

            return data;
        }

        public List<Category> SortCategoriesByName()
        {
            GetAllCategories(); // siyahı boşdursa NotFoundException
            return _categoryRepo.SortByName();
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
