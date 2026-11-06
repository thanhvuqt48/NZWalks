using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NZWalks.API.CustomActionFilters;
using NZWalks.API.Models.Domain;
using NZWalks.API.Models.DTO;
using NZWalks.API.Repositories;

namespace NZWalks.API.Controllers
{
    // https://localhost:7182/api/regions
    [Route("api/[controller]")]
    [ApiController]
    public class RegionsController : ControllerBase
    {
        private readonly IRegionRepository regionRepository;
        private readonly IMapper mapper;

        public RegionsController(IRegionRepository regionRepository, IMapper mapper)
        {
            this.regionRepository = regionRepository;
            this.mapper = mapper;
        }

        // GET ALL REGIONS
        // GET: https://localhost:7182/api/regions
        [HttpGet]
        [Authorize(Roles = "Reader")]
        public async Task<IActionResult> GetAll()
        {
            // Get Data From Database - Domain Models
            var regions = await regionRepository.GetAllAsync();

            //var regionsList = mapper.ProjectTo<RegionDto>(dbContext.Regions);

            // Return DTOs to Client
            return Ok(mapper.Map<List<RegionDto>>(regions));
        }

        // GET SINGLE REGION (Get Region By Id)
        // GET: https://localhost:7182/api/regions/{id}
        [HttpGet]
        [Route("{id:Guid}")]
        [Authorize(Roles = "Reader")]
        public async Task<IActionResult> GetById([FromRoute] Guid id)
        {
            //var region = dbContext.Regions.Find(id);

            var region = await regionRepository.GetByIdAsync(id);
            if (region == null)
            {
                return NotFound();
            }


            return Ok(mapper.Map<RegionDto>(region));
        }

        // POST To Create New Region
        // POST: https://localhost:7182/api/regions
        [HttpPost]
        [Authorize(Roles ="Writer")]
        public async Task<IActionResult> Create([FromBody] AddRegionRequestDto addRegionRequestDto)
        {
            if (ModelState.IsValid)
            {
                // Map or Convert DTO to Domain Model
                var region = mapper.Map<Region>(addRegionRequestDto);

                // Use Domain Model to Create Region in Database
                region = await regionRepository.CreateAsync(region);

                // Map Domain Model back to DTO
                var regionsDto = mapper.Map<RegionDto>(region);

                return CreatedAtAction(nameof(GetById), new { id = regionsDto.Id }, regionsDto);
            }
            else
            {
                return BadRequest(ModelState);
            }

        }

        // Update Region
        // PUT: https://localhost:7182/api/regions/{id}
        [HttpPut]
        [Route("{id:Guid}")]
        [ValidateModel]
        [Authorize(Roles = "Writer")]
        public async Task<IActionResult> Update([FromRoute(Name = "id")] Guid Id, [FromBody] UpdateRegionRequestDto updateRegionRequestDto)
        {
            // Map DTO to Domain Model
            var regionDomainModel = mapper.Map<Region>(updateRegionRequestDto);


            // Check if Region Exists in Database
            regionDomainModel = await regionRepository.UpdateAsync(Id, regionDomainModel);

            if (regionDomainModel == null)
            {
                return NotFound();
            }

            return Ok(mapper.Map<RegionDto>(regionDomainModel));
        }

        // Delete Region
        // DELETE: https://localhost:7182/api/regions/{id}
        [HttpDelete]
        [Route("{id:Guid}")]
        [Authorize(Roles = "Writer")]
        public async Task<IActionResult> Delete([FromRoute] Guid id)
        {
            var region = await regionRepository.DeleteAsync(id);

            if (region == null)
            {
                return NotFound();
            }

            return Ok(mapper.Map<RegionDto>(region));
        }
    }
}
