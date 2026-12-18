using EFCoreDemo.Persistence.Entities;
using EFCoreDemo.Services.Interfaces;
using FastEndpoints;
using FastEndpoints.Swagger;
using Microsoft.EntityFrameworkCore;

namespace EFCoreDemo.Api.Endpoints.Products;

public sealed record ProductResponse(
    int Id,
    string Name,
    decimal Price,
    DateTime CreatedAtUtc)
{
    public static ProductResponse From(Product product) =>
        new(product.Id, product.Name, product.Price, product.CreatedAtUtc);
}

public sealed class GetProductsEndpoint(
    IDataService<Product> products) : EndpointWithoutRequest<List<ProductResponse>>
{
    public override void Configure()
    {
        Get("/products");
        AllowAnonymous();
        Description(b => b
            .WithSummary("Lists all products.")
            .WithDescription("Returns all products ordered by ID.")
            .Produces<List<ProductResponse>>(StatusCodes.Status200OK)
            .AutoTagOverride("Products"));
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        Response = await products.Query()
            .AsNoTracking()
            .OrderBy(x => x.Id)
            .Select(x => new ProductResponse(x.Id, x.Name, x.Price, x.CreatedAtUtc))
            .ToListAsync(ct);
    }
}
