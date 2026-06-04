using ErrorOr;

namespace Gulafshan.Domain.Errors;

public static class DomainErrors
{
    public static class Auth
    {
        public static readonly Error SellerRequired =
            Error.Forbidden("Auth.SellerRequired", "Bu amal uchun seller huquqi talab qilinadi.");
    }

    public static class Product
    {
        public static readonly Error NotFound =
            Error.NotFound("Product.NotFound", "Mahsulot topilmadi.");
    }

    public static class Media
    {
        public static readonly Error UnsupportedType =
            Error.Validation("Media.UnsupportedType",
                "Faqat JPEG, PNG, WebP rasm va MP4, WebM video formatlar qo'llab-quvvatlanadi.");

        public static readonly Error FileTooLarge =
            Error.Validation("Media.FileTooLarge",
                "Fayl hajmi chegaradan oshdi. Rasm max 10 MB, video max 50 MB.");

        public static readonly Error ImageLimitReached =
            Error.Validation("Media.ImageLimitReached",
                "Mahsulotga maksimum 10 ta rasm qo'shish mumkin.");

        public static readonly Error VideoLimitReached =
            Error.Validation("Media.VideoLimitReached",
                "Mahsulotga maksimum 2 ta video qo'shish mumkin.");

        public static readonly Error NotFound =
            Error.NotFound("Media.NotFound", "Media topilmadi.");
    }
}
