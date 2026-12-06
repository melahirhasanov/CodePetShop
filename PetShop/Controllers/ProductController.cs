using System.Globalization;
using Domain.Models;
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

        public ProductController()
        {
            _productService = new ProductService();
        }

        public void Create()
        {
            try
            {
                ConsoleColorHelper.Blue("Məhsulun adını daxil edin:");
                string name = Console.ReadLine()!;
                ConsoleColorHelper.Blue("Məhsulun sayını daxil edin:");
                int count = int.Parse(Console.ReadLine()!);
                ConsoleColorHelper.Blue("Məhsulun qiymətini daxil edin:");
                decimal price = ReadPrice();
                ConsoleColorHelper.Blue("Kateqoriyanın Id-sini daxil edin:");
                int categoryId = int.Parse(Console.ReadLine()!);

                _productService.CreateProduct(new Product { Name = name, Count = count, Price = price }, categoryId);
                ConsoleColorHelper.Green(ResponseMessage.ProductCreated);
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

        public void Update()
        {
            try
            {
                ConsoleColorHelper.Blue("Yenilənəcək məhsulun Id-sini daxil edin:");
                int id = int.Parse(Console.ReadLine()!);
                _productService.GetProductById(id);

                ConsoleColorHelper.Blue("Yeni adı daxil edin:");
                string name = Console.ReadLine()!;
                ConsoleColorHelper.Blue("Yeni sayı daxil edin:");
                int count = int.Parse(Console.ReadLine()!);
                ConsoleColorHelper.Blue("Yeni qiyməti daxil edin:");
                decimal price = ReadPrice();
                ConsoleColorHelper.Blue("Yeni kateqoriyanın Id-sini daxil edin:");
                int categoryId = int.Parse(Console.ReadLine()!);

                _productService.UpdateProduct(id, new Product { Name = name, Count = count, Price = price }, categoryId);
                ConsoleColorHelper.Green(ResponseMessage.ProductUpdated);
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
                ConsoleColorHelper.Blue("Silinəcək məhsulun Id-sini daxil edin:");
                int id = int.Parse(Console.ReadLine()!);

                _productService.DeleteProductById(id);
                ConsoleColorHelper.Green(ResponseMessage.ProductDeleted);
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

        public void GetById()
        {
            try
            {
                ConsoleColorHelper.Blue("Məhsulun Id-sini daxil edin:");
                int id = int.Parse(Console.ReadLine()!);

                var product = _productService.GetProductById(id);
                ConsoleColorHelper.Green(product.ToDisplay());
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

        public void SearchByName()
        {
            try
            {
                ConsoleColorHelper.Blue("Axtarış üçün mətni daxil edin:");
                string name = Console.ReadLine()!;

                foreach (var item in _productService.SearchProductsByName(name))
                    ConsoleColorHelper.Green(item.ToDisplay());
            }
            catch (Exception ex)
            {
                ConsoleColorHelper.Red(ex.Message);
            }
        }

        public void FilterByCategoryName()
        {
            try
            {
                ConsoleColorHelper.Blue("Kateqoriyanın adını daxil edin:");
                string categoryName = Console.ReadLine()!;

                foreach (var item in _productService.FilterProductsByCategoryName(categoryName))
                    ConsoleColorHelper.Green(item.ToDisplay());
            }
            catch (Exception ex)
            {
                ConsoleColorHelper.Red(ex.Message);
            }
        }

        public void SortByPrice()
        {
            try
            {
                foreach (var item in _productService.SortProductsByPrice())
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
                foreach (var item in _productService.GetAllProducts())
                    ConsoleColorHelper.Green(item.ToDisplay());
            }
            catch (Exception ex)
            {
                ConsoleColorHelper.Red(ex.Message);
            }
        }

        // 12.5 və 12,5 hər ikisi qəbul olunur
        private static decimal ReadPrice()
        {
            string input = Console.ReadLine()!.Replace(',', '.');
            return decimal.Parse(input, CultureInfo.InvariantCulture);
        }
    }
}
