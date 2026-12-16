using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopApp.Models;

/// <summary>Товар магазина.</summary>
public class Product
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Укажите название товара")]
    [StringLength(100)]
    [Display(Name = "Название")]
    public string Name { get; set; } = "";

    [StringLength(1000)]
    [Display(Name = "Описание")]
    public string? Description { get; set; }

    [Required]
    [Column(TypeName = "decimal(18,2)")]
    [Range(0.01, 9999999, ErrorMessage = "Цена должна быть положительной")]
    [Display(Name = "Цена")]
    public decimal Price { get; set; }

    [StringLength(300)]
    [Display(Name = "Фото")]
    public string ImagePath { get; set; } = "/images/noimage.svg";
}
