using EFCoreDemo.Persistence.Entities;
using EFCoreDemo.Services.Interfaces;
using FastEndpoints;
using FastEndpoints.Swagger;
using Microsoft.EntityFrameworkCore;

namespace EFCoreDemo.Api.Endpoints.Products;

public sealed class GetProductByIdEndpoint(
    IDataService<Product> products) : EndpointWithoutRequest<ProductResponse>
{
    public override void Configure()
    {
        Get("/products/{id:int}");
        AllowAnonymous();
        Description(b => b
            .WithSummary("Loads one product by ID.")
            .WithDescription("Returns a single product if found, or 404 when not found.")
            .Produces<ProductResponse>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status404NotFound)
            .AutoTagOverride("Products"));
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        var id = Route<int>("id");
        if (id <= 0)
            ThrowError("Product ID must be greater than zero.", StatusCodes.Status400BadRequest);

        var product = await products.Query(x => x.Id == id)
            .AsNoTracking()
            .FirstOrDefaultAsync(ct);

        if (product is null)
        {
            await Send.NotFoundAsync(ct);
            return;
        }

        await Send.OkAsync(ProductResponse.From(product), ct);
    }
}
