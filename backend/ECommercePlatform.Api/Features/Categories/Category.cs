
namespace ECommercePlatform.Api.Features.Categories;

public class Category
{
    public int CategoryId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Products.Product> Products { get; set; }
        = new List<Products.Product>();
}
