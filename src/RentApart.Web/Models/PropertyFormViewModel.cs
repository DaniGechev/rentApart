using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using RentApart.Data.Models;

namespace RentApart.Web.Models;

public class PropertyFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Моля, въведете заглавие.")]
    [StringLength(100, MinimumLength = 5, ErrorMessage = "Заглавието трябва да е между {2} и {1} знака.")]
    [Display(Name = "Заглавие")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Моля, въведете описание.")]
    [StringLength(2000, MinimumLength = 20, ErrorMessage = "Описанието трябва да е между {2} и {1} знака.")]
    [Display(Name = "Описание")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Моля, въведете адрес.")]
    [StringLength(200, MinimumLength = 5, ErrorMessage = "Адресът трябва да е между {2} и {1} знака.")]
    [Display(Name = "Адрес")]
    public string Address { get; set; } = string.Empty;

    [Range(1d, 100000000d, ErrorMessage = "Цената трябва да е между {1} и {2}.")]
    [Display(Name = "Цена (€)")]
    public decimal Price { get; set; }

    [Range(1d, 100000d, ErrorMessage = "Квадратурата трябва да е между {1} и {2} кв.м.")]
    [Display(Name = "Квадратура (кв.м)")]
    public double Area { get; set; }

    [Range(1, 50, ErrorMessage = "Броят стаи трябва да е между {1} и {2}.")]
    [Display(Name = "Брой стаи")]
    public int Rooms { get; set; } = 1;

    [EnumDataType(typeof(ListingType), ErrorMessage = "Моля, изберете тип на обявата.")]
    [Display(Name = "Тип на обявата")]
    public ListingType ListingType { get; set; } = ListingType.Sale;

    [Range(1, int.MaxValue, ErrorMessage = "Моля, изберете град.")]
    [Display(Name = "Град")]
    public int CityId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Моля, изберете тип на имота.")]
    [Display(Name = "Тип на имота")]
    public int PropertyTypeId { get; set; }

    [ValidateNever]
    public List<SelectListItem> Cities { get; set; } = new();

    [ValidateNever]
    public List<SelectListItem> PropertyTypes { get; set; } = new();

    [ValidateNever]
    public List<SelectListItem> ListingTypes { get; set; } = new();
}
