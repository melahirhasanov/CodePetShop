namespace Service.Helpers.Constants
{
    public static class ResponseMessage
    {
        public const string IdCannotBeNull = "Id boş ola bilməz.";
        public const string NameCannotBeEmpty = "Ad boş və ya yalnız boşluqlardan ibarət ola bilməz.";
        public const string InvalidFormat = "Yanlış format! Zəhmət olmasa düzgün rəqəm daxil edin.";
        public const string InvalidOption = "Yanlış seçim! Zəhmət olmasa 0-15 arası rəqəm daxil edin.";
        public const string SearchTextCannotBeEmpty = "Axtarış mətni boş ola bilməz.";

        public const string CategoryCreated = "Kateqoriya uğurla yaradıldı.";
        public const string CategoryUpdated = "Kateqoriya uğurla yeniləndi.";
        public const string CategoryDeleted = "Kateqoriya uğurla silindi.";
        public const string CategoryNotFound = "Id = {0} olan kateqoriya tapılmadı.";
        public const string CategoryHasProducts = "Kateqoriyanı silmək olmaz: ona bağlı {0} məhsul var.";
        public const string CategoryListEmpty = "Kateqoriya siyahısı boşdur.";
        public const string CategorySearchNotFound = "Adında \"{0}\" olan kateqoriya tapılmadı.";

        public const string ProductCreated = "Məhsul uğurla yaradıldı.";
        public const string ProductUpdated = "Məhsul uğurla yeniləndi.";
        public const string ProductDeleted = "Məhsul uğurla silindi.";
        public const string ProductNotFound = "Id = {0} olan məhsul tapılmadı.";
        public const string ProductListEmpty = "Məhsul siyahısı boşdur.";
        public const string ProductSearchNotFound = "Adında \"{0}\" olan məhsul tapılmadı.";
        public const string ProductFilterNotFound = "\"{0}\" adlı kateqoriyada məhsul tapılmadı.";
        public const string CountCannotBeNegative = "Məhsul sayı mənfi ola bilməz.";
        public const string PriceCannotBeNegative = "Məhsul qiyməti mənfi ola bilməz.";
    }
}
