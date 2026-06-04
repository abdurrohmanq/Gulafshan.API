using Gulafshan.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<Product> Products { get; }
    DbSet<ProductMedia> ProductMedia { get; }
    DbSet<Seller> Sellers { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
