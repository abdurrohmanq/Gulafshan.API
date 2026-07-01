using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Domain.Entities;
using Gulafshan.Infrastructure.Outbox;
using Gulafshan.Infrastructure.Persistence.Extensions;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Infrastructure.Persistence;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : DbContext(options), IApplicationDbContext
{
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Seller> Sellers => Set<Seller>();
    public DbSet<Address> Addresses => Set<Address>();
    public DbSet<Country> Countries => Set<Country>();
    public DbSet<City> Cities => Set<City>();
    public DbSet<Region> Regions => Set<Region>();
    public DbSet<Store> Stores => Set<Store>();
    public DbSet<StoreLogo> StoreLogos => Set<StoreLogo>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<CategoryAttribute> CategoryAttributes => Set<CategoryAttribute>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ProductMedia> ProductMedias => Set<ProductMedia>();
    public DbSet<ProductAttributeValue> ProductAttributeValues => Set<ProductAttributeValue>();
    public DbSet<ProductVariant> ProductVariants => Set<ProductVariant>();
    public DbSet<CareGuide> CareGuides => Set<CareGuide>();
    public DbSet<Wishlist> Wishlists => Set<Wishlist>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<ReviewMedia> ReviewMedias => Set<ReviewMedia>();
    public DbSet<ProductInquiry> ProductInquiries => Set<ProductInquiry>();
    public DbSet<InquiryMessage> InquiryMessages => Set<InquiryMessage>();
    public DbSet<InquiryMedia> InquiryMedias => Set<InquiryMedia>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<CartItem> CartItems => Set<CartItem>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<SellerEarning> SellerEarnings => Set<SellerEarning>();
    public DbSet<Payout> Payouts => Set<Payout>();
    public DbSet<RefundRequest> RefundRequests => Set<RefundRequest>();
    public DbSet<RefundMedia> RefundMedia => Set<RefundMedia>();
    public DbSet<Banner> Banners => Set<Banner>();
    public DbSet<PaymeTransaction> PaymeTransactions => Set<PaymeTransaction>();
    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        modelBuilder.SetSoftDeleteFilter();
        modelBuilder.ConfigureLocalizableEntities();
    }
}
