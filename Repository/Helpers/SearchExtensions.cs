namespace Repository.Helpers
{
    // Böyük/kiçik hərf fərqi olmadan müqayisə (Azərbaycan İ, I, ı, i hərfləri eyni sayılır)
    public static class SearchExtensions
    {
        public static bool ContainsText(this string source, string value) =>
            source.ToSearchKey().Contains(value.ToSearchKey(), StringComparison.Ordinal);

        public static bool EqualsText(this string source, string value) =>
            source.ToSearchKey() == value.ToSearchKey();

        private static string ToSearchKey(this string text) =>
            text.Trim()
                .Replace('İ', 'i')
                .Replace('I', 'i')
                .Replace('ı', 'i')
                .ToLowerInvariant();
    }
}
