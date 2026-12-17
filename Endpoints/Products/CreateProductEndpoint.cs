using EFCoreDemo.Data;
using EFCoreDemo.Models;
using FastEndpoints;
using FluentValidation;

namespace EFCoreDemo.Endpoints.Products;

public sealed class CreateProductRequest
{
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
}

public sealed class CreateProductValidator : Validator<CreateProductRequest>
{
    public CreateProductValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .Must(name => name.Trim().Length <= 100)
            .WithMessage("Name must be between 1 and 100 characters.");

        RuleFor(x => x.Price)
            .GreaterThanOrEqualTo(0);
    }
}

public sealed class CreateProductEndpoint(AppDbContext db) : Endpoint<CreateProductRequest, Product>
{
    public override void Configure()
    {
        Post("/products");
        AllowAnonymous();
    }

    public override async Task HandleAsync(CreateProductRequest req, CancellationToken ct)
    {
        var product = new Product
        {
            Name = req.Name.Trim(),
            Price = req.Price
        };

        db.Products.Add(product);
        await db.SaveChangesAsync(ct);

        await Send.CreatedAtAsync<GetProductByIdEndpoint>(
            new { id = product.Id },
            product,
            cancellation: ct);
    }
}
