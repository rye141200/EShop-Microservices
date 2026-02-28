namespace Catalog.API.Products.CreateProduct;

public record CreateProductRequest(
    string Name,
    List<string> Categories,
    string Description,
    string ImageFile,
    decimal Price
);

public record CreateProductResponse(Guid Id);

public class CreateProductEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost(
                "/product",
                async (CreateProductRequest request, ISender sender) =>
                {
                    var createProductCommand = request.Adapt<CreateProductCommand>();

                    var result = await sender.Send(createProductCommand);

                    var response = result.Adapt<CreateProductResponse>();

                    return Results.Created($"/products/{response.Id}", response);
                }
            )
            .WithName("Create product")
            .Produces<CreateProductResponse>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .WithSummary("Creates a product")
            .WithDescription("Create product")
            .WithTags("Products");
    }
}
