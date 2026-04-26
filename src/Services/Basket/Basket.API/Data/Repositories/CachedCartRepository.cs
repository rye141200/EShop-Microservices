using System.Text.Json;
using Microsoft.Extensions.Caching.Distributed;

namespace Basket.API.Data.Repositories;

public class CachedCartRepository(ICartRepository repository, IDistributedCache cache)
    : ICartRepository
{
    public async Task<bool> DeleteCartAsync(
        string userName,
        CancellationToken cancellationToken = default
    )
    {
        await repository.DeleteCartAsync(userName, cancellationToken);
        await cache.RemoveAsync(userName, cancellationToken);
        return true;
    }

    public async Task<Cart> GetCartAsync(
        string userName,
        CancellationToken cancellationToken = default
    )
    {
        var cachedCart = await cache.GetStringAsync(userName, cancellationToken);
        if (!string.IsNullOrEmpty(cachedCart))
            return JsonSerializer.Deserialize<Cart>(cachedCart)
                ?? throw new InternalServerException(
                    $"Couldn't deserialize cache for user {userName}"
                );

        var cart = await repository.GetCartAsync(userName, cancellationToken);
        await cache.SetStringAsync(userName, JsonSerializer.Serialize(cart), cancellationToken);

        return cart;
    }

    public async Task<Cart> StoreCartAsync(Cart cart, CancellationToken cancellationToken = default)
    {
        await repository.StoreCartAsync(cart, cancellationToken);
        await cache.SetStringAsync(
            cart.UserName,
            JsonSerializer.Serialize(cart),
            cancellationToken
        );
        return cart;
    }
}
