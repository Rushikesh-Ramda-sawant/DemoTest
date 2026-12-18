using EFCoreDemo.Persistence.Entities;
using EFCoreDemo.Services.Interfaces;
using FastEndpoints;
using FastEndpoints.Swagger;

namespace EFCoreDemo.Api.Endpoints.Products;

public sealed record CreateProductRequest
{
    public string Name { get; init; } = string.Empty;
    public decimal Price { get; init; }
}

public sealed class CreateProductEndpoint(
    IDataService<Product> products) : Endpoint<CreateProductRequest, ProductResponse>
{
    public override void Configure()
    {
        Post("/products");
        AllowAnonymous();
        Description(b => b
            .WithSummary("Creates a new product.")
            .WithDescription("Validates the request payload and persists a new product to SQL Server.")
            .Produces<ProductResponse>(StatusCodes.Status201Created)
            .Produces(StatusCodes.Status400BadRequest)
            .AutoTagOverride("Products"));
    }

    public override async Task HandleAsync(CreateProductRequest request, CancellationToken ct)
    {


        if (request is null)
            ThrowError("A product request payload is required.", StatusCodes.Status400BadRequest);

        var name = request.Name?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(name) || name.Length > 100)
            ThrowError("Product name is required and must not exceed 100 characters.", StatusCodes.Status400BadRequest);

        if (request.Price < 0)
            ThrowError("Product price must be zero or greater.", StatusCodes.Status400BadRequest);

        var product = new Product
        {
            Name = name,
            Price = request.Price
        };

        await products.Add(product, ct);

        Response = ProductResponse.From(product);
        await Send.CreatedAtAsync<GetProductByIdEndpoint>(
            new { id = Response.Id },
            Response,
            cancellation: ct);
    }
}
