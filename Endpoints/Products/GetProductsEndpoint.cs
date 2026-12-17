using EFCoreDemo.Data;
using EFCoreDemo.Models;
using FastEndpoints;
using Microsoft.EntityFrameworkCore;

namespace EFCoreDemo.Endpoints.Products;

public sealed class GetProductsEndpoint(AppDbContext db) : EndpointWithoutRequest<List<Product>>
{
    public override void Configure()
    {
        Get("/products");
        AllowAnonymous();
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        var products = await db.Products
            .AsNoTracking()
            .OrderBy(p => p.Id)
            .ToListAsync(ct);

        await Send.OkAsync(products, ct);
    }
}
