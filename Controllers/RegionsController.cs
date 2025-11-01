//using Microsoft.AspNetCore.Components;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using NZWalksAPI_Ver1._0.CustomActionFilters;
using NZWalksAPI_Ver1._0.Data;
using NZWalksAPI_Ver1._0.Models.Domain;
using NZWalksAPI_Ver1._0.Models.DTO;
using NZWalksAPI_Ver1._0.Repository;
using System.Collections.Generic;
using System.Text.Json;

namespace NZWalksAPI_Ver1._0.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegionsController : ControllerBase
    {
        private readonly NZWalksDbContext dbContext;
        private readonly IRepository repository;
        private readonly IMapper mapper;
        private readonly ILogger<RegionsController> logger;

        public RegionsController(NZWalksDbContext dbContext, IRepository repository, IMapper mapper, ILogger<RegionsController> logger)
        {
            this.dbContext = dbContext;
            this.repository = repository;
            this.mapper = mapper;
            this.logger = logger;
        }

        //Get All Regions
        [HttpGet]
        //[ValidateModel]
        //[Authorize(Roles ="Reader")]
        public async Task<IActionResult> GetAll()
        {
            logger.LogInformation("GetAllRegions Action Method was invoked");

            //map data from database to Domian Modal
            var RegionsDomain = await repository.GetAllAsync();
            //await dbContext.Regions.ToArrayAsync();

            //Map Domain Modal to DTO
            logger.LogInformation($"Finished get all region request with data:{JsonSerializer.Serialize(RegionsDomain)}");

            var regionDto = mapper.Map<List<RegionDto>>(RegionsDomain);

            //return DTO
            return Ok(regionDto);

            #region
            //Domain Modal to Dto
            //var regionDto = new List<RegionDto>();
            //foreach (var RegionDomain in RegionsDomain)
            //{
            //    regionDto.Add(new RegionDto()
            //    {
            //        Id= RegionDomain.Id,
            //        Name= RegionDomain.Name,
            //        Code= RegionDomain.Code,
            //        RegionImageUrl= RegionDomain.RegionImageUrl
            //    });
            //}
            #endregion
        }

        //get Single region by id
        [HttpGet]
        [Route("{id:Guid}")]
        [ValidateModel]
        //[Authorize(Roles ="Reader")]
        public async Task<IActionResult> GetById([FromRoute] Guid id)
        {
            //get data from database to Domain Model
            var RegionDomain = await repository.GetByIdAsync(id);
            //await dbContext.Regions.FirstOrDefaultAsync(x => x.Id == id);

            if (RegionDomain == null)
            {
                return NotFound();
            }

            //map Domain Modal to DTO
            var RegionDto = mapper.Map<RegionDto>(RegionDomain);

            //return DTO
            return Ok(RegionDto);


            #region
            //map Domain Modal to DTO
            //var RegionDto = new RegionDto
            //{
            //    Id = RegionDomain.Id,
            //    Name = RegionDomain.Name,
            //    Code = RegionDomain.Code,
            //    RegionImageUrl = RegionDomain.RegionImageUrl
            //};
            #endregion
        }

        //create new Region
        [HttpPost]
        //[ValidateModel]
        //[Authorize(Roles ="Writer")]
        public async Task<IActionResult> Create([FromBody] AddRegionRequestDto addRegionRequestDto)
        {
            //map DTO to Domin Model
            var RegionDomianModel = mapper.Map<Region>(addRegionRequestDto);

            //map Domain Model to create New Region
            RegionDomianModel = await repository.CreateAsync(RegionDomianModel);

            //map Domian Model back to DTO
            var regionDto = mapper.Map<RegionDto>(RegionDomianModel);

            //return
            return CreatedAtAction(nameof(GetById), new { id = regionDto.Id }, regionDto);

            #region
            //var RegionDomianModel = new Region
            //{
            //    Code = addRegionRequestDto.Code,
            //    Name = addRegionRequestDto.Name,
            //    RegionImageUrl = addRegionRequestDto.RegionImageUrl
            //};



            //dbContext.Regions.Add(RegionDomianModel);
            //await dbContext.SaveChangesAsync();

            //map Domian Model back to DTO
            //var regionDto = new RegionDto
            //{
            //    Id = RegionDomianModel.Id,
            //    Name = RegionDomianModel.Name,
            //    Code = RegionDomianModel.Code,
            //    RegionImageUrl = RegionDomianModel.RegionImageUrl
            //};
            #endregion
        }

        [HttpPut]
        [Route("{Id:Guid}")]
        [ValidateModel]
        //[Authorize(Roles ="Writer")]
        public async Task<IActionResult> Update([FromRoute] Guid Id, [FromBody] UpdateRegionRequestDto updateRegionRequestDto)
        {

            //map DTO to domain modal
            var RegionDomain = mapper.Map<Region>(updateRegionRequestDto);

            RegionDomain = await repository.UpdateAsync(Id, RegionDomain);

            if (RegionDomain == null)
            {
                return NotFound();
            }

            return Ok(mapper.Map<RegionDto>(RegionDomain));

            #region
            //var RegionDomain = new Region
            //{
            //    Code = updateRegionRequestDto.Code,
            //    Name = updateRegionRequestDto.Name,
            //    RegionImageUrl = updateRegionRequestDto.RegionImageUrl
            //};
            //var RegionDto = new RegionDto()
            //{
            //    Id = RegionDomain.Id,
            //    Code = RegionDomain.Code,
            //    Name = RegionDomain.Name,
            //    RegionImageUrl = RegionDomain.RegionImageUrl,
            //};



            //check if the region Exist or not
            //var RegionDomain = await dbContext.Regions.FirstOrDefaultAsync(x => x.Id == Id);
            //map DTO to DomainModel 
            //RegionDomain.Code = updateRegionRequestDto.Code;
            //RegionDomain.Name = updateRegionRequestDto.Name;
            //RegionDomain.RegionImageUrl = updateRegionRequestDto.RegionImageUrl;

            ////map Region DomainModel to database
            ////await repository.UpdateAsync(Id, updateRegionRequestDto);

            //dbContext.Regions.Update(RegionDomain);
            //await dbContext.SaveChangesAsync();

            //map DomainModel to DTO
            #endregion
        }

        [HttpDelete]
        [Route("{Id:Guid}")]
        public async Task<IActionResult?> Delete([FromRoute] Guid Id)
        {
            //var RegionDomain = await dbContext.Regions.FirstOrDefaultAsync(x => x.Id == Id);
            var RegionDomain = await repository.DeleteAsync(Id);

            if (RegionDomain == null)
            {
                return NotFound();
            }
            return Ok(mapper.Map<RegionDto>(RegionDomain));

            #region
            //dbContext.Regions.Remove(RegionDomain);
            //await dbContext.SaveChangesAsync();

            //map Domain Model to DTO
            //var RegionDto = new RegionDto()
            //{
            //    Code = RegionDomain.Code,
            //    Name = RegionDomain.Name,
            //    RegionImageUrl = RegionDomain.RegionImageUrl
            //};
            #endregion
        }
    }
}
