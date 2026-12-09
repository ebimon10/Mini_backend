namespace MiniShop.Models.DTOs;

public class OrderItemDto
{
    public int OrderItemId { get; set; }

    public int ProductId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal LineTotal { get; set; }
}

public class OrderDto
{
    public int OrderId { get; set; }

    public string UserId { get; set; } = string.Empty;

    public string CustomerName { get; set; } = string.Empty;

    public string CustomerEmail { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public decimal TotalAmount { get; set; }

    public string? AdminRemarks { get; set; }

    public DateTime CreatedOn { get; set; }

    public List<OrderItemDto> Items { get; set; } = new();
}

public class OrderDecisionDto
{
    public string? Remarks { get; set; }
}