using Microsoft.EntityFrameworkCore;
using RentApart.Data;
using RentApart.Data.Models;

namespace RentApart.Services;

public class PropertyService : IPropertyService
{
    private readonly ApplicationDbContext _db;

    public PropertyService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<List<Property>> GetAllAsync()
    {
        return await _db.Properties
            .AsNoTracking()
            .Include(p => p.City)
            .Include(p => p.PropertyType)
            .OrderByDescending(p => p.CreatedOn)
            .ToListAsync();
    }

    public async Task<Property?> GetByIdAsync(int id)
    {
        return await _db.Properties
            .AsNoTracking()
            .Include(p => p.City)
            .Include(p => p.PropertyType)
            .Include(p => p.Owner)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<int> CreateAsync(Property property)
    {
        property.CreatedOn = DateTime.UtcNow;
        _db.Properties.Add(property);
        await _db.SaveChangesAsync();
        return property.Id;
    }

    public async Task<bool> UpdateAsync(Property updated, string userId, bool isAdmin)
    {
        var property = await _db.Properties.FirstOrDefaultAsync(p => p.Id == updated.Id);

        if (property == null || !CanModify(property, userId, isAdmin))
        {
            return false;
        }

        property.Title = updated.Title;
        property.Description = updated.Description;
        property.Address = updated.Address;
        property.Price = updated.Price;
        property.Area = updated.Area;
        property.Rooms = updated.Rooms;
        property.ListingType = updated.ListingType;
        property.CityId = updated.CityId;
        property.PropertyTypeId = updated.PropertyTypeId;

        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id, string userId, bool isAdmin)
    {
        var property = await _db.Properties.FirstOrDefaultAsync(p => p.Id == id);

        if (property == null || !CanModify(property, userId, isAdmin))
        {
            return false;
        }

        _db.Properties.Remove(property);
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<List<City>> GetCitiesAsync()
    {
        return await _db.Cities.AsNoTracking().OrderBy(c => c.Name).ToListAsync();
    }

    public async Task<List<PropertyType>> GetPropertyTypesAsync()
    {
        return await _db.PropertyTypes.AsNoTracking().OrderBy(t => t.Name).ToListAsync();
    }

    private static bool CanModify(Property property, string userId, bool isAdmin)
    {
        return isAdmin || property.OwnerId == userId;
    }
}
