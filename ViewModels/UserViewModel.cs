using ShopApp.Models;

namespace ShopApp.ViewModels;

/// <summary>Пользователь + список его ролей (для таблицы в админке).</summary>
public class UserViewModel
{
    public ApplicationUser User { get; set; } = new();
    public IList<string> Roles { get; set; } = new List<string>();
}

/// <summary>Форма редактирования пользователя.</summary>
public class EditUserViewModel
{
    public string Id { get; set; } = "";

    [System.ComponentModel.DataAnnotations.Required]
    [System.ComponentModel.DataAnnotations.EmailAddress(ErrorMessage = "Некорректный e-mail")]
    public string Email { get; set; } = "";

    [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "Укажите имя")]
    public string FullName { get; set; } = "";

    [System.ComponentModel.DataAnnotations.Required]
    public string SelectedRole { get; set; } = "User";
}
