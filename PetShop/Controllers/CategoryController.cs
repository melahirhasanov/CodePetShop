using Domain.Models;
using PetShop.Helpers;
using Service.Helpers.Constants;
using Service.Helpers.Exceptions;
using Service.Helpers.Extensions;
using Service.Services;
using Service.Services.IServices;

namespace PetShop.Controllers
{
    internal class CategoryController
    {
        private readonly ICategoryService _categoryService;

        public CategoryController()
        {
            _categoryService = new CategoryService();
        }

        public void Create() => Execute(() =>
        {
            string name = ConsoleInput.ReadText("Kateqoriyanın adını daxil edin:",
                text => _categoryService.ValidateName(text));

            _categoryService.CreateCategory(new Category { Name = name });
            ConsoleColorHelper.Green(ResponseMessage.CategoryCreated);
        });

        public void Update() => Execute(() =>
        {
            _categoryService.GetAllCategories();

            int id = ReadExistingId("Yenilənəcək kateqoriyanın Id-sini daxil edin:");
            var category = _categoryService.GetCategoryById(id);
            ConsoleColorHelper.Cyan(category.ToDisplay());
            ConsoleColorHelper.Yellow(ResponseMessage.KeepOldValueHint);

            string name = ConsoleInput.ReadText($"Yeni adı daxil edin ({category.Name}):",
                text => _categoryService.ValidateName(text, id),
                defaultValue: category.Name);

            _categoryService.UpdateCategory(id, new Category { Name = name });
            ConsoleColorHelper.Green(ResponseMessage.CategoryUpdated);
        });

        public void Delete() => Execute(() =>
        {
            _categoryService.GetAllCategories();

            int id = ReadExistingId("Silinəcək kateqoriyanın Id-sini daxil edin:");
            int productCount = _categoryService.CountProducts(id);

            string question = productCount > 0
                ? string.Format(ResponseMessage.ConfirmDeleteCategoryWithProducts, productCount)
                : ResponseMessage.ConfirmDelete;

            if (!ConsoleInput.Confirm(question))
            {
                ConsoleColorHelper.Yellow(ResponseMessage.DeleteCancelled);
                return;
            }

            _categoryService.DeleteCategoryById(id, deleteProducts: true);
            ConsoleColorHelper.Green(productCount > 0
                ? string.Format(ResponseMessage.CategoryDeletedWithProducts, productCount)
                : ResponseMessage.CategoryDeleted);
        });

        public void GetById() => Execute(() =>
        {
            _categoryService.GetAllCategories();

            int id = ReadExistingId("Kateqoriyanın Id-sini daxil edin:");
            ConsoleColorHelper.Green(_categoryService.GetCategoryById(id).ToDisplay());
        });

        public void SortByName() => Execute(() =>
        {
            foreach (var item in _categoryService.SortCategoriesByName())
                ConsoleColorHelper.Green(item.ToDisplay());
        });

        public void SearchByName() => Execute(() =>
        {
            string text = ConsoleInput.ReadText("Axtarış üçün mətni daxil edin:", NotEmpty);

            foreach (var item in _categoryService.SearchCategoriesByName(text))
                ConsoleColorHelper.Green(item.ToDisplay());
        });

        public void GetAll() => Execute(() =>
        {
            foreach (var item in _categoryService.GetAllCategories())
                ConsoleColorHelper.Green(item.ToDisplay());
        });

        private int ReadExistingId(string prompt) =>
            ConsoleInput.ReadInt(prompt, id => _categoryService.GetCategoryById(id));

        private static string NotEmpty(string text) =>
            text.IsEmpty() ? throw new ValidationException(ResponseMessage.SearchTextCannotBeEmpty) : text;

        private static void Execute(Action action)
        {
            try
            {
                action();
            }
            catch (InputCancelledException ex)
            {
                ConsoleColorHelper.Yellow(ex.Message);
            }
            catch (Exception ex)
            {
                ConsoleColorHelper.Red(ex.Message);
            }
        }
    }
}
