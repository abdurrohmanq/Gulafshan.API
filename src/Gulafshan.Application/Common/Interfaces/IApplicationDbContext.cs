using Gulafshan.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<Customer> Customers { get; }
    DbSet<Store> Stores { get; }
    DbSet<StoreLogo> StoreLogos { get; }
    DbSet<Seller> Sellers { get; }
    DbSet<Address> Addresses { get; }
    DbSet<City> Cities { get; }
    DbSet<Category> Categories { get; }
    DbSet<CategoryAttribute> CategoryAttributes { get; }
    DbSet<ProductAttributeValue> ProductAttributeValues { get; }
    DbSet<Product> Products { get; }
    DbSet<ProductVariant> ProductVariants { get; }
    DbSet<CareGuide> CareGuides { get; }
    DbSet<ProductMedia> ProductMedias { get; }
    DbSet<Review> Reviews { get; }
    DbSet<ReviewMedia> ReviewMedias { get; }
    DbSet<ProductInquiry> ProductInquiries { get; }
    DbSet<InquiryMessage> InquiryMessages { get; }
    DbSet<InquiryMedia> InquiryMedias { get; }
    DbSet<Wishlist> Wishlists { get; }
    DbSet<CartItem> CartItems { get; }
    DbSet<Order> Orders { get; }
    DbSet<OrderItem> OrderItems { get; }
    DbSet<Payment> Payments { get; }
    DbSet<Country> Countries { get; }
    DbSet<Region> Regions { get; }
    DbSet<Notification> Notifications { get; }
    DbSet<SellerEarning> SellerEarnings { get; }
    DbSet<Payout> Payouts { get; }
    DbSet<RefundRequest> RefundRequests { get; }
    DbSet<RefundMedia> RefundMedia { get; }
    DbSet<Banner> Banners { get; }
    DbSet<PaymeTransaction> PaymeTransactions { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
