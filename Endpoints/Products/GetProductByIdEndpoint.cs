using EFCoreDemo.Data;
using EFCoreDemo.Models;
using FastEndpoints;
using Microsoft.EntityFrameworkCore;

namespace EFCoreDemo.Endpoints.Products;

public sealed class GetProductByIdRequest
{
    public int Id { get; set; }
}

public sealed class GetProductByIdEndpoint(AppDbContext db) : Endpoint<GetProductByIdRequest, Product>
{
    public override void Configure()
    {
        Get("/products/{id:int}");
        AllowAnonymous();
    }

    public override async Task HandleAsync(GetProductByIdRequest req, CancellationToken ct)
    {
        var product = await db.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == req.Id, ct);

        if (product is null)
        {
            await Send.NotFoundAsync(ct);
            return;
        }

        await Send.OkAsync(product, ct);
    }
}
