using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using NZWalksAPI_Ver1._0.Data;
using NZWalksAPI_Ver1._0.Models.Domain;

namespace NZWalksAPI_Ver1._0.Repository
{
    public class SQLWalkRepository : IWalkRepository
    {
        private readonly NZWalksDbContext dbContext;

        public SQLWalkRepository(NZWalksDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public async Task<Walk> CreateAsync(Walk walk)
        {
            await dbContext.Walks.AddAsync(walk);
            await dbContext.SaveChangesAsync();
            return walk;
        }

        public async Task<Walk?> DeleteAsync(Guid Id)
        {
            var ExistingWalk= await dbContext.Walks.FirstOrDefaultAsync(x=>x.Id==Id);
            if(ExistingWalk== null)
            {
                return null;
            }
            dbContext.Walks.Remove(ExistingWalk);
            await dbContext.SaveChangesAsync();
            return ExistingWalk;
        }

        public async Task<List<Walk>> GetAllAsync([FromQuery] string? FilterOn = null, [FromQuery] string? FilterQuery = null , string? Sortby=null, [FromQuery] bool? isAscending =true)
        {
            var walk = dbContext.Walks.Include("Difficulty").Include("Region").AsQueryable();
            
            //filtering
            if(string.IsNullOrWhiteSpace(FilterOn)==false && string.IsNullOrWhiteSpace(FilterQuery)==false)
            {
                if(FilterOn.Equals("Name", StringComparison.OrdinalIgnoreCase))
                {
                    walk=walk.Where(x => x.Name.Contains(FilterQuery));
                }
            }

            //Sorting
            if(string.IsNullOrWhiteSpace(Sortby)==false)
            {
                if(Sortby.Equals("Name", StringComparison.OrdinalIgnoreCase))
                {
                    walk = (bool)isAscending ? walk.OrderByDescending(x => x.Name) : walk.OrderBy(x => x.Name);
                }
                else if(Sortby.Equals("Length", StringComparison.OrdinalIgnoreCase))
                {
                    walk = (bool)isAscending ? walk.OrderBy(x => x.LengthInKm) : walk.OrderByDescending(x => x.LengthInKm);
                }
            }

            return await walk.ToListAsync();
            //return await dbContext.Walks.Include("Difficulty").Include("Region").ToListAsync();
        }

        public async Task<Walk?> GetByIdAsync(Guid Id)
        {
            return await dbContext.Walks.Include("Difficulty").Include("Region").FirstOrDefaultAsync(x => x.Id == Id);
        }

        public async Task<Walk?> UpdateAsync(Guid Id, Walk walk)
        {
            var ExistingWalk=await dbContext.Walks.FirstOrDefaultAsync(x=> x.Id == Id);

            if(ExistingWalk == null)
            {
                return null;
            }
            
            ExistingWalk.Name = walk.Name;
            ExistingWalk.Description = walk.Description;
            ExistingWalk.LengthInKm = walk.LengthInKm;
            ExistingWalk.WalkImageUrl = walk.WalkImageUrl;
            ExistingWalk.DifficultyId = walk.DifficultyId;
            ExistingWalk.RegionId = walk.RegionId;

            await dbContext.SaveChangesAsync();
            return ExistingWalk;
        }
    }
}
