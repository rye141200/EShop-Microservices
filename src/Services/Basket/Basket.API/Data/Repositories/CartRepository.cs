namespace Basket.API.Data.Repositories;

public class CartRepository(IDocumentSession session) : ICartRepository
{
    public async Task<Cart> StoreCartAsync(Cart cart, CancellationToken cancellationToken = default)
    {
        session.Store(cart);
        await session.SaveChangesAsync(cancellationToken);
        return cart;
    }

    public async Task<bool> DeleteCartAsync(
        string userName,
        CancellationToken cancellationToken = default
    )
    {
        session.Delete<Cart>(userName);
        await session.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<Cart> GetCartAsync(
        string userName,
        CancellationToken cancellationToken = default
    )
    {
        var cart =
            await session.LoadAsync<Cart>(userName, cancellationToken)
            ?? throw new CartNotFoundException(userName);
        return cart;
    }
}
