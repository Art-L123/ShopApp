using Microsoft.AspNetCore.Identity;

namespace ShopApp.Models;

/// <summary>Пользователь приложения (расширяет стандартный IdentityUser).</summary>
public class ApplicationUser : IdentityUser
{
    public string? FullName { get; set; }
}
