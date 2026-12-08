using MiniShop.Models.Common;
using MiniShop.Models.Enums;

namespace MiniShop.Models.Entities;

public class Category : IAuditableEntity
{
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;

    public string CreatedBy { get; set; } = "system";
    public DateTime CreatedOn { get; set; }

    public string UpdatedBy { get; set; } = "system";
    public DateTime UpdatedOn { get; set; }

    public ICollection<Product> Products { get; set; } = new List<Product>();
}

public class Product : IAuditableEntity
{
    public int ProductId { get; set; }
    public int CategoryId { get; set; }

    public string ProductName { get; set; } = string.Empty;
    public string ProductDescription { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public string CreatedBy { get; set; } = "system";
    public DateTime CreatedOn { get; set; }

    public string UpdatedBy { get; set; } = "system";
    public DateTime UpdatedOn { get; set; }

    public Category Category { get; set; } = null!;

    public ICollection<ProductImage> Images { get; set; } = new List<ProductImage>();
}

public class ProductImage : IAuditableEntity
{
    public int ProductImageId { get; set; }
    public int ProductId { get; set; }

    public string ImagePath { get; set; } = string.Empty;

    public string CreatedBy { get; set; } = "system";
    public DateTime CreatedOn { get; set; }

    public string UpdatedBy { get; set; } = "system";
    public DateTime UpdatedOn { get; set; }

    public Product Product { get; set; } = null!;
}

public class CartItem : IAuditableEntity
{
    public int CartItemId { get; set; }
    public int ProductId { get; set; }

    public string UserId { get; set; } = string.Empty;
    public int Quantity { get; set; }

    public string CreatedBy { get; set; } = "system";
    public DateTime CreatedOn { get; set; }

    public string UpdatedBy { get; set; } = "system";
    public DateTime UpdatedOn { get; set; }

    public Product Product { get; set; } = null!;
    public ApplicationUser User { get; set; } = null!;
}

public class Order : IAuditableEntity
{
    public int OrderId { get; set; }
    public string UserId { get; set; } = string.Empty;

    public OrderStatus Status { get; set; } = OrderStatus.PendingApproval;
    public decimal TotalAmount { get; set; }

    public string? AdminRemarks { get; set; }

    public string CreatedBy { get; set; } = "system";
    public DateTime CreatedOn { get; set; }

    public string UpdatedBy { get; set; } = "system";
    public DateTime UpdatedOn { get; set; }

    public ApplicationUser User { get; set; } = null!;

    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}

public class OrderItem : IAuditableEntity
{
    public int OrderItemId { get; set; }
    public int OrderId { get; set; }
    public int ProductId { get; set; }

    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }

    public string CreatedBy { get; set; } = "system";
    public DateTime CreatedOn { get; set; }

    public string UpdatedBy { get; set; } = "system";
    public DateTime UpdatedOn { get; set; }

    public Order Order { get; set; } = null!;
    public Product Product { get; set; } = null!;
}