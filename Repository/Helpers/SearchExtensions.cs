namespace Repository.Helpers
{
    public static class SearchExtensions
    {
        public static bool ContainsText(this string source, string value) =>
            source.ToSearchKey().RemoveSpaces().Contains(value.ToSearchKey().RemoveSpaces(), StringComparison.Ordinal);

        public static bool EqualsText(this string source, string value) =>
            source.ToSearchKey() == value.ToSearchKey();

        private static string ToSearchKey(this string text) =>
            text.Trim()
                .Replace('İ', 'i')
                .Replace('I', 'i')
                .Replace('ı', 'i')
                .ToLowerInvariant();

        private static string RemoveSpaces(this string text) =>
            string.Concat(text.Where(c => !char.IsWhiteSpace(c)));
    }
}
