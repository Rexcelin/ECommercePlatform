
namespace ECommercePlatform.Api.Features.Categories;

public class Category
{
    public int CategoryId { get; set; }

    public string CategoryName { get; set; } = string.Empty;

    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Products.Product> Products { get; set; }
        = new List<Products.Product>();
}
