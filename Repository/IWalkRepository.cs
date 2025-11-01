using Microsoft.AspNetCore.Mvc;
using NZWalksAPI_Ver1._0.Models.Domain;
using NZWalksAPI_Ver1._0.Models.DTO;
using System.Threading.Tasks;

namespace NZWalksAPI_Ver1._0.Repository
{
    public interface IWalkRepository
    {
        Task<Walk> CreateAsync(Walk walk);
        Task<List<Walk>> GetAllAsync([FromQuery] string? FilterOn=null, [FromQuery] string? FilterQuery=null, [FromQuery] string? Sortby=null, [FromQuery] bool? isAscending = null);

        Task<Walk?> GetByIdAsync(Guid Id);
        Task<Walk?> UpdateAsync(Guid Id, Walk walk);

        Task<Walk?> DeleteAsync(Guid Id);
    }
}
