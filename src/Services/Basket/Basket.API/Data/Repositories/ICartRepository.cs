using Basket.API.Models;

namespace Basket.API.Data.Repositories;

public interface ICartRepository
{
    Task<Cart> GetCartAsync(string userName, CancellationToken cancellationToken = default);
    Task<Cart> StoreCartAsync(Cart cart, CancellationToken cancellationToken = default);
    Task<bool> DeleteCartAsync(string userName, CancellationToken cancellationToken = default);
}
