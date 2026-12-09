using Domain.Models;

namespace Service.Services.IServices
{
    public interface ICategoryService
    {
        void CreateCategory(Category category);
        void UpdateCategory(int? categoryId, Category category);
        void DeleteCategoryById(int? categoryId, bool deleteProducts = false);
        Category GetCategoryById(int? categoryId);
        List<Category> SortCategoriesByName();
        List<Category> SearchCategoriesByName(string name);
        List<Category> GetAllCategories();
        string ValidateName(string? name, int? excludeId = null);
        int CountProducts(int? categoryId);
    }
}
