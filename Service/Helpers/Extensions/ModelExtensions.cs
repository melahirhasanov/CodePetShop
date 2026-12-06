using Domain.Models;

namespace Service.Helpers.Extensions
{
    public static class ModelExtensions
    {
        private const string DateFormat = "dd.MM.yyyy HH:mm";

        public static string ToDisplay(this Category category) =>
            $"Id: {category.Id} | Ad: {category.Name} | Yaradılma tarixi: {category.CreatedDate.ToString(DateFormat)}";

        public static string ToDisplay(this Product product) =>
            $"Id: {product.Id} | Ad: {product.Name} | Say: {product.Count} | Qiymət: {product.Price:0.00} AZN | " +
            $"Kateqoriya: {product.Category.Name} | Yaradılma tarixi: {product.CreatedDate.ToString(DateFormat)}";
    }
}
