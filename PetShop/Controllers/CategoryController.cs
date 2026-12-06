using Domain.Models;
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

        public void Create()
        {
            try
            {
                ConsoleColorHelper.Blue("Kateqoriyanın adını daxil edin:");
                string name = Console.ReadLine()!;

                _categoryService.CreateCategory(new Category { Name = name });
                ConsoleColorHelper.Green(ResponseMessage.CategoryCreated);
            }
            catch (Exception ex)
            {
                ConsoleColorHelper.Red(ex.Message);
            }
        }

        public void Update()
        {
            try
            {
                ConsoleColorHelper.Blue("Yenilənəcək kateqoriyanın Id-sini daxil edin:");
                int id = int.Parse(Console.ReadLine()!);
                _categoryService.GetCategoryById(id);

                ConsoleColorHelper.Blue("Yeni adı daxil edin:");
                string name = Console.ReadLine()!;

                _categoryService.UpdateCategory(id, new Category { Name = name });
                ConsoleColorHelper.Green(ResponseMessage.CategoryUpdated);
            }
            catch (FormatException)
            {
                ConsoleColorHelper.Red(ResponseMessage.InvalidFormat);
            }
            catch (NotFoundException ex)
            {
                ConsoleColorHelper.Red(ex.Message);
            }
            catch (Exception ex)
            {
                ConsoleColorHelper.Red(ex.Message);
            }
        }

        public void Delete()
        {
            try
            {
                ConsoleColorHelper.Blue("Silinəcək kateqoriyanın Id-sini daxil edin:");
                int id = int.Parse(Console.ReadLine()!);

                _categoryService.DeleteCategoryById(id);
                ConsoleColorHelper.Green(ResponseMessage.CategoryDeleted);
            }
            catch (FormatException)
            {
                ConsoleColorHelper.Red(ResponseMessage.InvalidFormat);
            }
            catch (NotFoundException ex)
            {
                ConsoleColorHelper.Red(ex.Message);
            }
            catch (CategoryHasProductsException ex)
            {
                ConsoleColorHelper.Yellow(ex.Message);
            }
            catch (Exception ex)
            {
                ConsoleColorHelper.Red(ex.Message);
            }
        }

        public void GetById()
        {
            try
            {
                ConsoleColorHelper.Blue("Kateqoriyanın Id-sini daxil edin:");
                int id = int.Parse(Console.ReadLine()!);

                var category = _categoryService.GetCategoryById(id);
                ConsoleColorHelper.Green(category.ToDisplay());
            }
            catch (FormatException)
            {
                ConsoleColorHelper.Red(ResponseMessage.InvalidFormat);
            }
            catch (NotFoundException ex)
            {
                ConsoleColorHelper.Red(ex.Message);
            }
            catch (Exception ex)
            {
                ConsoleColorHelper.Red(ex.Message);
            }
        }

        public void SortByName()
        {
            try
            {
                foreach (var item in _categoryService.SortCategoriesByName())
                    ConsoleColorHelper.Green(item.ToDisplay());
            }
            catch (Exception ex)
            {
                ConsoleColorHelper.Red(ex.Message);
            }
        }

        public void SearchByName()
        {
            try
            {
                ConsoleColorHelper.Blue("Axtarış üçün mətni daxil edin:");
                string name = Console.ReadLine()!;

                foreach (var item in _categoryService.SearchCategoriesByName(name))
                    ConsoleColorHelper.Green(item.ToDisplay());
            }
            catch (Exception ex)
            {
                ConsoleColorHelper.Red(ex.Message);
            }
        }

        public void GetAll()
        {
            try
            {
                foreach (var item in _categoryService.GetAllCategories())
                    ConsoleColorHelper.Green(item.ToDisplay());
            }
            catch (Exception ex)
            {
                ConsoleColorHelper.Red(ex.Message);
            }
        }
    }
}
