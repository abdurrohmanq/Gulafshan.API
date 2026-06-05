namespace Gulafshan.Domain.Entities;

public sealed class Wishlist
{
    public Guid CustomerId { get; private set; }
    public Guid ProductId { get; private set; }
    public DateTime AddedAtUtc { get; private set; }

    public Customer Customer { get; private set; } = null!;
    public Product Product { get; private set; } = null!;

    private Wishlist() { }

    public static Wishlist Create(Guid customerId, Guid productId)
        => new()
        {
            CustomerId = customerId,
            ProductId = productId,
            AddedAtUtc = DateTime.UtcNow
        };
}
