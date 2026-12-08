using Microsoft.AspNetCore.Identity;
using MiniShop.Models.Common;

namespace MiniShop.Models.Entities;

public class ApplicationUser : IdentityUser, IAuditableEntity
{
    public string FullName { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string? EncryptedPhone { get; set; }

    public string CreatedBy { get; set; } = "system";
    public DateTime CreatedOn { get; set; }

    public string UpdatedBy { get; set; } = "system";
    public DateTime UpdatedOn { get; set; }

    public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
    public ICollection<Order> Orders { get; set; } = new List<Order>();
}

public class ApplicationRole : IdentityRole, IAuditableEntity
{
    public ApplicationRole()
    {
    }

    public ApplicationRole(string roleName) : base(roleName)
    {
    }

    public string CreatedBy { get; set; } = "system";
    public DateTime CreatedOn { get; set; }

    public string UpdatedBy { get; set; } = "system";
    public DateTime UpdatedOn { get; set; }
}

public class ApplicationUserRole : IdentityUserRole<string>, IAuditableEntity
{
    public string CreatedBy { get; set; } = "system";
    public DateTime CreatedOn { get; set; }

    public string UpdatedBy { get; set; } = "system";
    public DateTime UpdatedOn { get; set; }
}