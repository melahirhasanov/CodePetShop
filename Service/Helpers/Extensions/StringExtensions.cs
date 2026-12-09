using System.Text.RegularExpressions;
using Service.Helpers.Constants;
using Service.Helpers.Exceptions;

namespace Service.Helpers.Extensions
{
    public static class StringExtensions
    {
        private const int NameMinLength = 2;
        private const int NameMaxLength = 50;

        public static bool IsEmpty(this string? text) => string.IsNullOrWhiteSpace(text);

        public static string NormalizeName(this string text) =>
            Regex.Replace(text.Trim(), @"\s+", " ");

        public static string ToValidName(this string? name)
        {
            if (name.IsEmpty())
                throw new ValidationException(ResponseMessage.NameCannotBeEmpty);

            string normalized = name!.NormalizeName();

            if (normalized.Length < NameMinLength || normalized.Length > NameMaxLength)
                throw new ValidationException(string.Format(ResponseMessage.NameInvalidLength, NameMinLength, NameMaxLength));

            if (!normalized.Any(char.IsLetter))
                throw new ValidationException(ResponseMessage.NameMustContainLetter);

            if (normalized.Contains('|'))
                throw new ValidationException(ResponseMessage.NameHasInvalidChar);

            return normalized;
        }
    }
}