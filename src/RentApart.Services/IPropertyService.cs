using RentApart.Data.Models;

namespace RentApart.Services;

public interface IPropertyService
{
    Task<List<Property>> GetAllAsync();

    Task<Property?> GetByIdAsync(int id);

    Task<int> CreateAsync(Property property);

    Task<bool> UpdateAsync(Property updated, string userId, bool isAdmin);

    Task<bool> DeleteAsync(int id, string userId, bool isAdmin);

    Task<List<City>> GetCitiesAsync();

    Task<List<PropertyType>> GetPropertyTypesAsync();
}
