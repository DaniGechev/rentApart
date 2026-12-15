using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using RentApart.Data.Models;
using RentApart.Services;
using RentApart.Web.Infrastructure;
using RentApart.Web.Models;

namespace RentApart.Web.Controllers;

[Authorize]
public class PropertiesController : Controller
{
    private readonly IPropertyService _service;
    private readonly UserManager<ApplicationUser> _userManager;

    public PropertiesController(IPropertyService service, UserManager<ApplicationUser> userManager)
    {
        _service = service;
        _userManager = userManager;
    }

    [AllowAnonymous]
    public async Task<IActionResult> Index()
    {
        var properties = await _service.GetAllAsync();
        return View(properties);
    }

    [AllowAnonymous]
    public async Task<IActionResult> Details(int id)
    {
        var property = await _service.GetByIdAsync(id);

        if (property == null)
        {
            return NotFound();
        }

        return View(property);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = new PropertyFormViewModel();
        await FillListsAsync(model);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PropertyFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await FillListsAsync(model);
            return View(model);
        }

        var property = new Property
        {
            Title = model.Title,
            Description = model.Description,
            Address = model.Address,
            Price = model.Price,
            Area = model.Area,
            Rooms = model.Rooms,
            ListingType = model.ListingType,
            CityId = model.CityId,
            PropertyTypeId = model.PropertyTypeId,
            OwnerId = _userManager.GetUserId(User)!
        };

        var id = await _service.CreateAsync(property);
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var property = await _service.GetByIdAsync(id);

        if (property == null)
        {
            return NotFound();
        }

        if (!CanModify(property))
        {
            return Forbid();
        }

        var model = new PropertyFormViewModel
        {
            Id = property.Id,
            Title = property.Title,
            Description = property.Description,
            Address = property.Address,
            Price = property.Price,
            Area = property.Area,
            Rooms = property.Rooms,
            ListingType = property.ListingType,
            CityId = property.CityId,
            PropertyTypeId = property.PropertyTypeId
        };

        await FillListsAsync(model);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, PropertyFormViewModel model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        var existing = await _service.GetByIdAsync(id);

        if (existing == null)
        {
            return NotFound();
        }

        if (!CanModify(existing))
        {
            return Forbid();
        }

        if (!ModelState.IsValid)
        {
            await FillListsAsync(model);
            return View(model);
        }

        var updated = new Property
        {
            Id = model.Id,
            Title = model.Title,
            Description = model.Description,
            Address = model.Address,
            Price = model.Price,
            Area = model.Area,
            Rooms = model.Rooms,
            ListingType = model.ListingType,
            CityId = model.CityId,
            PropertyTypeId = model.PropertyTypeId
        };

        await _service.UpdateAsync(updated, _userManager.GetUserId(User)!, User.IsInRole(IdentitySeeder.AdminRole));
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var property = await _service.GetByIdAsync(id);

        if (property == null)
        {
            return NotFound();
        }

        if (!CanModify(property))
        {
            return Forbid();
        }

        return View(property);
    }

    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var property = await _service.GetByIdAsync(id);

        if (property == null)
        {
            return NotFound();
        }

        if (!CanModify(property))
        {
            return Forbid();
        }

        await _service.DeleteAsync(id, _userManager.GetUserId(User)!, User.IsInRole(IdentitySeeder.AdminRole));
        return RedirectToAction(nameof(Index));
    }

    private bool CanModify(Property property)
    {
        return property.OwnerId == _userManager.GetUserId(User) || User.IsInRole(IdentitySeeder.AdminRole);
    }

    private async Task FillListsAsync(PropertyFormViewModel model)
    {
        var cities = await _service.GetCitiesAsync();
        var types = await _service.GetPropertyTypesAsync();

        model.Cities = cities.Select(c => new SelectListItem(c.Name, c.Id.ToString())).ToList();
        model.PropertyTypes = types.Select(t => new SelectListItem(t.Name, t.Id.ToString())).ToList();
        model.ListingTypes = new List<SelectListItem>
        {
            new("Продажба", ((int)ListingType.Sale).ToString()),
            new("Наем", ((int)ListingType.Rent).ToString())
        };
    }
}
