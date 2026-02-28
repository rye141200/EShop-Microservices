namespace Catalog.API.Products.UpdateProduct;

public record UpdateProductCommand(
    Guid Id,
    string Name,
    List<string> Category,
    string Description,
    string ImageFile,
    decimal Price
) : ICommand<UpdateProductResult>;

public record UpdateProductResult(bool Success);

public class UpdateProductHandler(IDocumentSession session)
    : ICommandHandler<UpdateProductCommand, UpdateProductResult>
{
    public async Task<UpdateProductResult> Handle(
        UpdateProductCommand command,
        CancellationToken cancellationToken
    )
    {
        var product =
            await session.LoadAsync<Product>(command.Id, cancellationToken)
            ?? throw new ProductNotFoundException();

        product.UpdateProduct(
            command.Name,
            command.Category,
            command.Description,
            command.ImageFile,
            command.Price
        );

        session.Update(product);
        await session.SaveChangesAsync(cancellationToken);

        return new(true);
    }
}
