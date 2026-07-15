using ErrorOr;

namespace Gulafshan.Domain.Errors;

public static class DomainErrors
{
    public static class Auth
    {
        public static readonly Error SellerRequired =
            Error.Forbidden("Auth.SellerRequired", "Bu amal uchun seller huquqi talab qilinadi.");

        public static readonly Error AdminRequired =
            Error.Forbidden("Auth.AdminRequired", "Bu amal uchun admin huquqi talab qilinadi.");

        public static readonly Error CustomerRequired =
            Error.Forbidden("Auth.CustomerRequired", "Bu amal uchun customer huquqi talab qilinadi.");

        public static readonly Error NotAuthenticated =
            Error.Unauthorized("Auth.NotAuthenticated", "Bu amal uchun tizimga kirish talab qilinadi.");
    }

    public static class Notification
    {
        public static readonly Error NotFound =
            Error.NotFound("Notification.NotFound", "Bildirishnoma topilmadi.");
    }

    public static class Earning
    {
        public static readonly Error NotHeld =
            Error.Validation("Earning.NotHeld", "Daromad hold holatida emas.");

        public static readonly Error HoldNotExpired =
            Error.Validation("Earning.HoldNotExpired", "Hold davri hali tugamagan.");

        public static readonly Error CannotReverse =
            Error.Validation("Earning.CannotReverse", "Daromadni qaytarib bo'lmaydi (hold oynasi yopiq).");
    }

    public static class Payout
    {
        public static readonly Error NotFound =
            Error.NotFound("Payout.NotFound", "Payout topilmadi.");

        public static readonly Error NoAvailableEarnings =
            Error.Validation("Payout.NoAvailableEarnings", "Sotuvchida to'lanadigan (available) daromad yo'q.");

        public static readonly Error AlreadyProcessed =
            Error.Conflict("Payout.AlreadyProcessed", "Payout allaqachon ko'rib chiqilgan.");

        public static readonly Error NoBankCard =
            Error.Validation("Payout.NoBankCard", "Sotuvchining bank kartasi kiritilmagan.");
    }

    public static class Refund
    {
        public static readonly Error OrderItemNotFound =
            Error.NotFound("Refund.OrderItemNotFound", "Buyurtma elementi topilmadi.");

        public static readonly Error NotFound =
            Error.NotFound("Refund.NotFound", "Refund so'rovi topilmadi.");

        public static readonly Error WindowClosed =
            Error.Validation("Refund.WindowClosed", "Refund oynasi yopiq (yetkazilmagan yoki muddat o'tgan).");

        public static readonly Error AlreadyRequested =
            Error.Conflict("Refund.AlreadyRequested", "Bu mahsulot uchun refund so'rovi allaqachon mavjud.");

        public static readonly Error MediaRequired =
            Error.Validation("Refund.MediaRequired", "Isbot uchun kamida bitta rasm kerak.");

        public static readonly Error AlreadyReviewed =
            Error.Conflict("Refund.AlreadyReviewed", "Refund so'rovi allaqachon ko'rib chiqilgan.");

        public static readonly Error Forbidden =
            Error.Forbidden("Refund.Forbidden", "Bu refund so'roviga ruxsat yo'q.");

        public static readonly Error NotApproved =
            Error.Validation("Refund.NotApproved", "Refund tasdiqlanmagan — avval so'rovni tasdiqlang.");
    }

    public static class Banner
    {
        public static readonly Error NotFound =
            Error.NotFound("Banner.NotFound", "Banner topilmadi.");

        public static readonly Error ImageRequired =
            Error.Validation("Banner.ImageRequired", "Banner uchun avval rasm yuklang.");
    }

    public static class Payme
    {
        public static readonly Error NotConfigured =
            Error.Failure("Payme.NotConfigured", "Payme sozlamalari to'liq emas.");

        public static readonly Error PaymentNotFound =
            Error.NotFound("Payme.PaymentNotFound", "Bu buyurtma uchun kutilayotgan Payme to'lovi topilmadi.");

        public static readonly Error OrderNotPayable =
            Error.Conflict("Payme.OrderNotPayable", "Buyurtma to'lovga yaroqli emas.");
    }

    public static class Variant
    {
        public static readonly Error NotFound =
            Error.NotFound("Variant.NotFound", "Mahsulot varianti topilmadi.");

        public static readonly Error NotActive =
            Error.Validation("Variant.NotActive", "Bu mahsulot varianti hozir sotuvda emas.");

        public static readonly Error InsufficientStock =
            Error.Validation("Variant.InsufficientStock", "Omborda yetarli mahsulot mavjud emas.");

        public static readonly Error Forbidden =
            Error.Forbidden("Variant.Forbidden", "Bu variant ustida amal bajarish uchun ruxsat yo'q.");

        public static readonly Error CannotRemoveDefault =
            Error.Validation("Variant.CannotRemoveDefault", "Asosiy (default) variantni o'chirib bo'lmaydi.");

        public static readonly Error SkuAlreadyExists =
            Error.Conflict("Variant.SkuAlreadyExists", "Bu SKU bilan variant allaqachon mavjud.");
    }

    public static class Cart
    {
        public static readonly Error ItemNotFound =
            Error.NotFound("Cart.ItemNotFound", "Savatda bu mahsulot topilmadi.");

        public static readonly Error Empty =
            Error.Validation("Cart.Empty", "Savat bo'sh — buyurtma berib bo'lmaydi.");
    }

    public static class Category
    {
        public static readonly Error NotFound =
            Error.NotFound("Category.NotFound", "Kategoriya topilmadi.");

        public static readonly Error ParentNotFound =
            Error.NotFound("Category.ParentNotFound", "Ota kategoriya topilmadi.");

        public static readonly Error SlugAlreadyExists =
            Error.Conflict("Category.SlugAlreadyExists", "Bu slug bilan kategoriya allaqachon mavjud.");

        public static readonly Error CircularParent =
            Error.Validation("Category.CircularParent",
                "Kategoriya o'zini yoki o'z bolasini ota kategoriya qilib olishi mumkin emas.");

        public static readonly Error HasChildren =
            Error.Conflict("Category.HasChildren", "Bolalari bor kategoriyani o'chirish mumkin emas.");

        public static readonly Error HasProducts =
            Error.Conflict("Category.HasProducts", "Mahsulotlari bor kategoriyani o'chirish mumkin emas.");

        public static readonly Error NotActive =
            Error.Validation("Category.NotActive", "Bu kategoriya faol emas.");
    }

    public static class CategoryAttribute
    {
        public static readonly Error NotFound =
            Error.NotFound("CategoryAttribute.NotFound", "Kategoriya atributi topilmadi.");

        public static readonly Error SlugAlreadyExists =
            Error.Conflict("CategoryAttribute.SlugAlreadyExists",
                "Bu kategoriyada shu slug bilan atribut allaqachon mavjud.");

        public static readonly Error OptionsRequired =
            Error.Validation("CategoryAttribute.OptionsRequired",
                "Select turidagi atribut uchun kamida bitta variant kerak.");

        public static readonly Error RequiredValueMissing =
            Error.Validation("CategoryAttribute.RequiredValueMissing",
                "Majburiy atribut qiymati ko'rsatilmagan.");

        public static readonly Error InvalidValue =
            Error.Validation("CategoryAttribute.InvalidValue",
                "Atribut qiymati noto'g'ri (turi yoki ruxsat etilgan variantlarga mos emas).");

        public static readonly Error NotInCategory =
            Error.Validation("CategoryAttribute.NotInCategory",
                "Bu atribut mahsulot kategoriyasiga (yoki uning ota-toifalariga) tegishli emas.");
    }

    public static class Product
    {
        public static readonly Error NotFound =
            Error.NotFound("Product.NotFound", "Mahsulot topilmadi.");

        public static readonly Error SlugAlreadyExists =
            Error.Conflict("Product.SlugAlreadyExists", "Bu slug bilan mahsulot allaqachon mavjud.");

        public static readonly Error CareGuideRequired =
            Error.Validation("Product.CareGuideRequired",
                "Bu kategoriya uchun parvarish qo'llanmasi majburiy.");

        public static readonly Error Forbidden =
            Error.Forbidden("Product.Forbidden", "Bu mahsulot ustida amal bajarish uchun ruxsat yo'q.");
    }

    public static class Store
    {
        public static readonly Error NotFound =
            Error.NotFound("Store.NotFound", "Do'kon topilmadi.");

        public static readonly Error LogoNotFound =
            Error.NotFound("Store.LogoNotFound", "Do'kon logosi topilmadi.");

        public static readonly Error SlugAlreadyExists =
            Error.Conflict("Store.SlugAlreadyExists", "Bu slug bilan do'kon allaqachon mavjud.");

        public static readonly Error HasSellers =
            Error.Conflict("Store.HasSellers", "Sotuvchilari bor do'konni o'chirish mumkin emas.");

        public static readonly Error Forbidden =
            Error.Forbidden("Store.Forbidden", "Bu do'kon ustida amal bajarish uchun ruxsat yo'q.");
    }

    public static class City
    {
        public static readonly Error NotFound =
            Error.NotFound("City.NotFound", "Shahar topilmadi.");
    }

    public static class Review
    {
        public static readonly Error NotFound =
            Error.NotFound("Review.NotFound", "Sharh topilmadi.");

        public static readonly Error Forbidden =
            Error.Forbidden("Review.Forbidden", "Bu sharh ustida amal bajarish uchun ruxsat yo'q.");

        public static readonly Error NotPurchased =
            Error.Validation("Review.NotPurchased",
                "Sharh qoldirish uchun mahsulot sotib olingan va yetkazilgan bo'lishi kerak.");

        public static readonly Error AlreadyReviewed =
            Error.Conflict("Review.AlreadyReviewed", "Bu buyurtma elementi uchun allaqachon sharh qoldirgansiz.");
    }

    public static class Inquiry
    {
        public static readonly Error NotFound =
            Error.NotFound("Inquiry.NotFound", "So'rov topilmadi.");

        public static readonly Error MessageNotFound =
            Error.NotFound("Inquiry.MessageNotFound", "Xabar topilmadi.");

        public static readonly Error Forbidden =
            Error.Forbidden("Inquiry.Forbidden", "Bu so'rov ustida amal bajarish uchun ruxsat yo'q.");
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
            Error.Validation("Order.CannotCancel",
                "Bu buyurtmani bekor qilib bo'lmaydi (jo'natilgan yoki allaqachon yakunlangan).");

        public static readonly Error Forbidden =
            Error.Forbidden("Order.Forbidden", "Bu buyurtma ustida amal bajarish uchun ruxsat yo'q.");

        public static readonly Error InvalidShippingAddress =
            Error.Validation("Order.InvalidShippingAddress", "Yetkazib berish manzili noto'g'ri yoki sizga tegishli emas.");
    }

    public static class Payment
    {
        public static readonly Error NotFound =
            Error.NotFound("Payment.NotFound", "To'lov yozuvi topilmadi.");

        public static readonly Error AlreadyProcessed =
            Error.Validation("Payment.AlreadyProcessed", "Bu to'lov allaqachon qayta ishlangan.");

        public static readonly Error ProviderNotConfigured =
            Error.Failure("Payment.ProviderNotConfigured", "To'lov shlyuzi (refund) hali sozlanmagan.");

        public static readonly Error ProviderError =
            Error.Failure("Payment.ProviderError", "To'lov shlyuzida xatolik (refund bajarilmadi).");
    }

    public static class OrderItem
    {
        public static readonly Error NotFound =
            Error.NotFound("OrderItem.NotFound", "Buyurtma elementi topilmadi.");

        public static readonly Error Forbidden =
            Error.Forbidden("OrderItem.Forbidden", "Bu buyurtma elementi sizning do'koningizga tegishli emas.");

        public static readonly Error InvalidStatusTransition =
            Error.Validation("OrderItem.InvalidStatusTransition", "Bu holat o'zgarishi mumkin emas.");
    }

    public static class Address
    {
        public static readonly Error NotFound =
            Error.NotFound("Address.NotFound", "Manzil topilmadi.");

        public static readonly Error Forbidden =
            Error.Forbidden("Address.Forbidden", "Bu manzil sizga tegishli emas.");
    }

    public static class Geo
    {
        public static readonly Error GeocodeNotFound =
            Error.NotFound("Geo.GeocodeNotFound", "Berilgan so'rov uchun manzil topilmadi.");
    }

    public static class Customer
    {
        public static readonly Error NotFound =
            Error.NotFound("Customer.NotFound", "Mijoz topilmadi.");

        public static readonly Error AlreadyExists =
            Error.Conflict("Customer.AlreadyExists", "Bu foydalanuvchi allaqachon mijoz sifatida ro'yxatdan o'tgan.");

        public static readonly Error ProfileRequired =
            Error.Validation("Customer.ProfileRequired",
                "Buyurtma berishdan oldin mijoz profilini to'ldirish kerak.");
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
        public static readonly Error VariantNotBelongToProduct =
            Error.Validation("Media.VariantNotBelongToProduct",
                "Ko'rsatilgan variant bu mahsulotga tegishli emas.");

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
