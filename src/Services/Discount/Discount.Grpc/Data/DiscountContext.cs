using System;
using Discount.Grpc.Models;
using Microsoft.EntityFrameworkCore;

namespace Discount.Grpc.Data;

public class DiscountContext : DbContext
{
    public DbSet<Coupon> Coupons => Set<Coupon>();

    public DiscountContext(DbContextOptions<DiscountContext> options)
        : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .Entity<Coupon>()
            .HasData(
                new()
                {
                    Id = 1,
                    ProductName = "iPhone 17",
                    Description = "What a discount",
                    Amount = 100,
                },
                new()
                {
                    Id = 2,
                    ProductName = "Xiaomi Readme Realme hack",
                    Description = "What a discount",
                    Amount = 999,
                }
            );
        base.OnModelCreating(modelBuilder);
    }
}
