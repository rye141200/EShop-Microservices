using Basket.API.Data.Repositories;
using Basket.API.Models;

namespace Basket.API.Basket.Features.GetBasket;

public record GetBasketQuery(string UserName) : IQuery<GetBasketResult>;

public record GetBasketResult(Cart Cart);

public class GetBasketHandler(ICartRepository repository)
    : IQueryHandler<GetBasketQuery, GetBasketResult>
{
    public async Task<GetBasketResult> Handle(
        GetBasketQuery query,
        CancellationToken cancellationToken
    )
    {
        var basket = await repository.GetCartAsync(query.UserName, cancellationToken);

        return new GetBasketResult(basket);
    }
}
