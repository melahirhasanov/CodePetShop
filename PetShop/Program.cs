using PetShop.Controllers;
using PetShop.Helpers;
using Service.Helpers.Constants;
using Service.Helpers.Enums;
using Service.Helpers.Extensions;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

CategoryController categoryController = new CategoryController();
ProductController productController = new ProductController();

while (true)
{
    GetMenu();
    ConsoleColorHelper.Magenta("Zəhmət olmasa seçim edin:");
    string input = ConsoleInput.ReadLineOrExit();

    if (!ConsoleInput.TryParseInt(input, out int operation))
    {
        ConsoleColorHelper.Red(ResponseMessage.InvalidFormat);
        continue;
    }

    switch (operation)
    {
        case (int)Operation.CategoryCreate:
            categoryController.Create();
            break;
        case (int)Operation.CategoryUpdate:
            categoryController.Update();
            break;
        case (int)Operation.CategoryDelete:
            categoryController.Delete();
            break;
        case (int)Operation.CategoryGetById:
            categoryController.GetById();
            break;
        case (int)Operation.CategorySortByName:
            categoryController.SortByName();
            break;
        case (int)Operation.CategorySearchByName:
            categoryController.SearchByName();
            break;
        case (int)Operation.CategoryGetAll:
            categoryController.GetAll();
            break;
        case (int)Operation.ProductCreate:
            productController.Create();
            break;
        case (int)Operation.ProductUpdate:
            productController.Update();
            break;
        case (int)Operation.ProductDelete:
            productController.Delete();
            break;
        case (int)Operation.ProductGetById:
            productController.GetById();
            break;
        case (int)Operation.ProductSearchByName:
            productController.SearchByName();
            break;
        case (int)Operation.ProductFilterByCategoryName:
            productController.FilterByCategoryName();
            break;
        case (int)Operation.ProductSortByPrice:
            productController.SortByPrice();
            break;
        case (int)Operation.ProductGetAll:
            productController.GetAll();
            break;
        case (int)Operation.Exit:
            ConsoleColorHelper.Cyan("Proqramdan çıxılır...");
            return;
        default:
            ConsoleColorHelper.Red(ResponseMessage.InvalidOption);
            break;
    }
}

static void GetMenu()
{
    ConsoleColorHelper.Yellow("\n=============== SHOP APP ===============");
    Console.WriteLine(" 1 - Kateqoriya yarat");
    Console.WriteLine(" 2 - Kateqoriyanı yenilə");
    Console.WriteLine(" 3 - Kateqoriyanı Id ilə sil");
    Console.WriteLine(" 4 - Kateqoriyanı Id ilə göstər");
    Console.WriteLine(" 5 - Kateqoriyaları ada görə sırala (A-Z)");
    Console.WriteLine(" 6 - Kateqoriyaları ada görə axtar");
    Console.WriteLine(" 7 - Bütün kateqoriyaları göstər");
    Console.WriteLine(" 8 - Məhsul yarat");
    Console.WriteLine(" 9 - Məhsulu yenilə");
    Console.WriteLine("10 - Məhsulu Id ilə sil");
    Console.WriteLine("11 - Məhsulu Id ilə göstər");
    Console.WriteLine("12 - Məhsulları ada görə axtar");
    Console.WriteLine("13 - Məhsulları kateqoriya adına görə filtrlə");
    Console.WriteLine("14 - Məhsulları qiymətə görə sırala (ucuzdan bahaya)");
    Console.WriteLine("15 - Bütün məhsulları göstər");
    Console.WriteLine(" 0 - Çıxış");
    ConsoleColorHelper.Yellow("========================================");
}
