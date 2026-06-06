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

    public static class Store
    {
        public static readonly Error NotFound =
            Error.NotFound("Store.NotFound", "Do'kon topilmadi.");

        public static readonly Error LogoNotFound =
            Error.NotFound("Store.LogoNotFound", "Do'kon logosi topilmadi.");
    }

    public static class Review
    {
        public static readonly Error NotFound =
            Error.NotFound("Review.NotFound", "Sharh topilmadi.");
    }

    public static class Inquiry
    {
        public static readonly Error NotFound =
            Error.NotFound("Inquiry.NotFound", "So'rov topilmadi.");

        public static readonly Error MessageNotFound =
            Error.NotFound("Inquiry.MessageNotFound", "Xabar topilmadi.");
    }

    public static class Wishlist
    {
        public static readonly Error AlreadyExists =
            Error.Conflict("Wishlist.AlreadyExists", "Bu mahsulot allaqachon istaklar ro'yxatida mavjud.");

        public static readonly Error NotFound =
            Error.NotFound("Wishlist.NotFound", "Istaklar ro'yxatida bu mahsulot topilmadi.");
    }

    public static class Order
    {
        public static readonly Error NotFound =
            Error.NotFound("Order.NotFound", "Buyurtma topilmadi.");

        public static readonly Error CannotCancel =
            Error.Validation("Order.CannotCancel", "Bu buyurtma bekor qilinmaydi.");
    }

    public static class Customer
    {
        public static readonly Error NotFound =
            Error.NotFound("Customer.NotFound", "Mijoz topilmadi.");

        public static readonly Error AlreadyExists =
            Error.Conflict("Customer.AlreadyExists", "Bu foydalanuvchi allaqachon mijoz sifatida ro'yxatdan o'tgan.");
    }

    public static class Seller
    {
        public static readonly Error NotFound =
            Error.NotFound("Seller.NotFound", "Sotuvchi topilmadi.");

        public static readonly Error AlreadyExists =
            Error.Conflict("Seller.AlreadyExists", "Bu foydalanuvchi allaqachon sotuvchi sifatida ro'yxatdan o'tgan.");

        public static readonly Error Forbidden =
            Error.Forbidden("Seller.Forbidden", "Bu amal uchun ruxsat yo'q.");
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

        public static readonly Error ReviewImageLimitReached =
            Error.Validation("Media.ReviewImageLimitReached",
                "Sharhga maksimum 5 ta rasm qo'shish mumkin.");

        public static readonly Error ReviewVideoLimitReached =
            Error.Validation("Media.ReviewVideoLimitReached",
                "Sharhga maksimum 1 ta video qo'shish mumkin.");

        public static readonly Error InquiryImageLimitReached =
            Error.Validation("Media.InquiryImageLimitReached",
                "Xabarga maksimum 5 ta rasm qo'shish mumkin.");

        public static readonly Error InquiryVideoLimitReached =
            Error.Validation("Media.InquiryVideoLimitReached",
                "Xabarga maksimum 1 ta video qo'shish mumkin.");

        public static readonly Error NotFound =
            Error.NotFound("Media.NotFound", "Media topilmadi.");
    }
}
