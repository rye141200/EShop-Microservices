using System;

namespace Catalog.API.Products.DeleteProduct;

// public record DeleteProductRequest(Guid Id);

public record DeleteProductResponse(bool Success);

public class DeleteProductEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapDelete(
                "/products/{id}",
                async (Guid id, ISender sender) =>
                {
                    var result = await sender.Send(new DeleteProductCommand(id));

                    return Results.Ok(result.Adapt<DeleteProductResponse>());
                }
            )
            .WithName("DeleteProduct")
            .Produces<DeleteProductResponse>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .WithSummary("Deletes a product")
            .WithDescription("Deletes a product")
            .WithTags("Products");
        ;
    }
}
