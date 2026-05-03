using System;
using Microsoft.EntityFrameworkCore;

namespace Discount.Grpc.Data;

public static class Extensions
{
    public static async Task<IApplicationBuilder> UseMigrationAsync(
        this IApplicationBuilder applicationBuilder
    )
    {
        using var scope = applicationBuilder.ApplicationServices.CreateScope();
        using var dbContext = scope.ServiceProvider.GetRequiredService<DiscountContext>();

        await dbContext.Database.MigrateAsync();

        return applicationBuilder;
    }
}
