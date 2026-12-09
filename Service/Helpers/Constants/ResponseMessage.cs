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
        public const string PriceMustBePositive = "Məhsul qiyməti 0-dan böyük olmalıdır.";
        public const string PriceInvalidDecimals = "Qiymətdə vergüldən sonra ən çox 2 rəqəm ola bilər.";

        public const string NameInvalidLength = "Ad {0}-{1} simvol arasında olmalıdır.";
        public const string NameMustContainLetter = "Ad ən azı bir hərf olmalıdır (yalnız rəqəm və ya simvoldan ibarət ola bilməz).";
        public const string NameHasInvalidChar = "Adda '|' simvolu ola bilməz.";
        public const string NumberTooLarge = "Daxil edilən rəqəm çox böyükdür.";

        public const string CategoryAlreadyExists = "\"{0}\" adlı kateqoriya artıq mövcuddur.";
        public const string CategoryNameNotFound = "\"{0}\" adlı kateqoriya tapılmadı.";
        public const string ProductAlreadyExists = "\"{0}\" adlı məhsul bu kateqoriyada artıq mövcuddur.";

        public const string InvalidPriceFormat = "Yanlış format! Qiyməti 12, 12.5 və ya 12,50 şəklində daxil edin (vergüldən sonra ən çox 2 rəqəm).";
        public const string KeepOldValueHint = "Dəyişmək istəmədiyiniz sahəni boş buraxın (köhnə dəyər mötərizədə göstərilib).";

        public const string ConfirmInvalid = "Zəhmət olmasa \"b\" (bəli) və ya \"x\" (xeyr) daxil edin.";
        public const string ConfirmDelete = "Silmək istədiyinizə əminsiniz?";
        public const string ConfirmDeleteCategoryWithProducts = "Bu kateqoriyada {0} məhsul var. Kateqoriya məhsulları ilə birlikdə silinsin?";
        public const string ConfirmDeleteProductInStock = "Bu məhsuldan stokda {0} ədəd var. Yenə də silinsin?";
        public const string DeleteCancelled = "Silinmə ləğv edildi.";
        public const string CategoryDeletedWithProducts = "Kateqoriya və ona bağlı {0} məhsul silindi.";

        public const string CancelHint = "(ləğv etmək üçün \"q\" yazın)";
        public const string OperationCancelled = "Əməliyyat ləğv edildi.";
        public const string TooManyAttempts = "{0} dəfə səhv giriş edildi. Əməliyyat dayandırıldı.";

    }
}
