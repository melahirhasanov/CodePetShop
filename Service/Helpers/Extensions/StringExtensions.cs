namespace Service.Helpers.Extensions
{
    public static class StringExtensions
    {
        // Ad boş və ya yalnız boşluqdan ibarətdirsə true qaytarır
        public static bool IsEmpty(this string? text) => string.IsNullOrWhiteSpace(text);
    }
}
