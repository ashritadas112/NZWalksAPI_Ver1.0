using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;
using NZWalksAPI_Ver1._0.CustomActionFilters;
using NZWalksAPI_Ver1._0.Models.Domain;
using NZWalksAPI_Ver1._0.Models.DTO;
using NZWalksAPI_Ver1._0.Repository;
using System.Net;

namespace NZWalksAPI_Ver1._0.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WalksController : ControllerBase
    {
        private readonly IMapper mapper;
        private readonly IWalkRepository walkRepository;

        public WalksController(IMapper mapper, IWalkRepository walkRepository)
        {
            this.mapper = mapper;
            this.walkRepository = walkRepository;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] AddWalkRequestDto addWalkRequestDto) 
        {
            if (ModelState.IsValid)
            {
                //map DTO to Domain 
                var WalkDomainModal = mapper.Map<Walk>(addWalkRequestDto);

                //Save new Walk in to Database
                await walkRepository.CreateAsync(WalkDomainModal);

                //map DomainModal to DTO
                return Ok(mapper.Map<WalkDto>(WalkDomainModal));

            }
            else
            {
                return BadRequest(ModelState);
            }

        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] string? FilterOn, [FromQuery] string? FilterQuery, [FromQuery] string? Sortby, [FromQuery] bool? isAscending)
        {
            var WalkDomainModel = await walkRepository.GetAllAsync(FilterOn, FilterQuery, Sortby, isAscending ?? true);

            //create an exception
            throw new Exception("This a new expection");

            //map data from database to Domain modal
            //try
            //{
            //    throw new Exception("this is an error");

            //    var WalkDomainModel = await walkRepository.GetAllAsync(FilterOn, FilterQuery, Sortby, isAscending ?? true);

            //    //map Domain modal to DTO
            //    //return data
            //    return Ok(mapper.Map<List<WalkDto>>(WalkDomainModel));
            //}
            //catch (Exception ex)
            //{
            //    return Problem("Something went wrong", null, (int)HttpStatusCode.InternalServerError);
            //   // throw;
            //}
        }

        [HttpGet]
        [Route("{id:Guid}")]
        public async Task<IActionResult> GetById([FromRoute] Guid id)
        {
            //check if exist in DB then fetch data to DTO and show
            var walkDomainModel = await walkRepository.GetByIdAsync(id);
            if (walkDomainModel == null)
            {
                return NotFound();
            }
            return Ok(mapper.Map<WalkDto>(walkDomainModel));
        }

        [HttpPut]
        [Route("{id:Guid}")]
        [ValidateModel]
        public async Task<IActionResult> Update([FromRoute] Guid id, UpdateWalkRegionRequestDto updateWalkRegionRequestDto)
        {
            //map DTO to domain modal
            var walkDomainModel = mapper.Map<Walk>(updateWalkRegionRequestDto);

            walkDomainModel = await walkRepository.UpdateAsync(id, walkDomainModel);

            if (walkDomainModel == null)
            {
                return NotFound();
            }

            //map Domain model to DTO
            return Ok(mapper.Map<WalkDto>(walkDomainModel));

        }

        [HttpDelete]
        [Route("{id:Guid}")]
        public async Task<IActionResult> DeleteAsync([FromRoute] Guid id)
        {
            //map DTO to domain model
            //existingWalk = mapper.Map<Walk>(id);

            var existingWalk = await walkRepository.DeleteAsync(id);
            if (existingWalk == null)
            {
                return NotFound();
            }

            return Ok(mapper.Map<WalkDto>(existingWalk));
        }
    }
}