using Microsoft.EntityFrameworkCore;
using NZWalksAPI_Ver1._0.Models.Domain;

namespace NZWalksAPI_Ver1._0.Repository
{
    public interface IRepository
    {
        Task<List<Region>> GetAllAsync();
        Task<Region?> GetByIdAsync(Guid id);
        Task<Region> CreateAsync(Region region);
        Task<Region?> UpdateAsync(Guid Id, Region region);
        Task<Region?> DeleteAsync(Guid Id);
    }
}
