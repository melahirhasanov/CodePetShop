using Domain.Models;
using PetShop.Helpers;
using Service.Helpers.Constants;
using Service.Helpers.Exceptions;
using Service.Helpers.Extensions;
using Service.Services;
using Service.Services.IServices;

namespace PetShop.Controllers
{
    internal class ProductController
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;

        public ProductController()
        {
            _productService = new ProductService();
            _categoryService = new CategoryService();
        }

        public void Create() => Execute(() =>
        {
            _categoryService.GetAllCategories();

            int categoryId = ConsoleInput.ReadInt("Kateqoriyanın Id-sini daxil edin:",
                id => _categoryService.GetCategoryById(id));

            string name = ConsoleInput.ReadText("Məhsulun adını daxil edin:",
                text => _productService.ValidateName(text, categoryId));

            int count = ConsoleInput.ReadInt("Məhsulun sayını daxil edin:");
            decimal price = ConsoleInput.ReadPrice("Məhsulun qiymətini daxil edin:");

            _productService.CreateProduct(new Product { Name = name, Count = count, Price = price }, categoryId);
            ConsoleColorHelper.Green(ResponseMessage.ProductCreated);
        });

        public void Update() => Execute(() =>
        {
            _productService.GetAllProducts();

            int id = ReadExistingId("Yenilənəcək məhsulun Id-sini daxil edin:");
            var product = _productService.GetProductById(id);
            ConsoleColorHelper.Cyan(product.ToDisplay());
            ConsoleColorHelper.Yellow(ResponseMessage.KeepOldValueHint);

            int categoryId = ConsoleInput.ReadInt($"Yeni kateqoriyanın Id-si ({product.Category.Id}):",
                c => _categoryService.GetCategoryById(c),
                defaultValue: product.Category.Id);

            string name = ConsoleInput.ReadText($"Yeni ad ({product.Name}):",
                text => _productService.ValidateName(text, categoryId, id),
                defaultValue: product.Name);

            int count = ConsoleInput.ReadInt($"Yeni say ({product.Count}):", defaultValue: product.Count);
            decimal price = ConsoleInput.ReadPrice($"Yeni qiymət ({product.Price:0.00}):", defaultValue: product.Price);

            _productService.UpdateProduct(id, new Product { Name = name, Count = count, Price = price }, categoryId);
            ConsoleColorHelper.Green(ResponseMessage.ProductUpdated);
        });

        public void Delete() => Execute(() =>
        {
            _productService.GetAllProducts();

            int id = ReadExistingId("Silinəcək məhsulun Id-sini daxil edin:");
            var product = _productService.GetProductById(id);

            string question = product.Count > 0
                ? string.Format(ResponseMessage.ConfirmDeleteProductInStock, product.Count)
                : ResponseMessage.ConfirmDelete;

            if (!ConsoleInput.Confirm(question))
            {
                ConsoleColorHelper.Yellow(ResponseMessage.DeleteCancelled);
                return;
            }

            _productService.DeleteProductById(id);
            ConsoleColorHelper.Green(ResponseMessage.ProductDeleted);
        });

        public void GetById() => Execute(() =>
        {
            _productService.GetAllProducts();

            int id = ReadExistingId("Məhsulun Id-sini daxil edin:");
            ConsoleColorHelper.Green(_productService.GetProductById(id).ToDisplay());
        });

        public void SearchByName() => Execute(() =>
        {
            string text = ConsoleInput.ReadText("Axtarış üçün mətni daxil edin:", NotEmpty);

            foreach (var item in _productService.SearchProductsByName(text))
                ConsoleColorHelper.Green(item.ToDisplay());
        });

        public void FilterByCategoryName() => Execute(() =>
        {
            string categoryName = ConsoleInput.ReadText("Kateqoriyanın adını daxil edin:", NotEmpty);

            foreach (var item in _productService.FilterProductsByCategoryName(categoryName))
                ConsoleColorHelper.Green(item.ToDisplay());
        });

        public void SortByPrice() => Execute(() =>
        {
            foreach (var item in _productService.SortProductsByPrice())
                ConsoleColorHelper.Green(item.ToDisplay());
        });

        public void GetAll() => Execute(() =>
        {
            foreach (var item in _productService.GetAllProducts())
                ConsoleColorHelper.Green(item.ToDisplay());
        });

        private int ReadExistingId(string prompt) =>
            ConsoleInput.ReadInt(prompt, id => _productService.GetProductById(id));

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
