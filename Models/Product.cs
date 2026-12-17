using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace EFCoreDemo.Models;

public class Product
{
    public int Id { get; set; }

    [MaxLength(100)]
    public required string Name { get; set; }

    [Precision(18, 2)]
    public decimal Price { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
