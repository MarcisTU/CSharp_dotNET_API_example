using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NZWalks.API.CustomActionFilters;
using NZWalks.API.Data;
using NZWalks.API.Models.Domain;
using NZWalks.API.Models.DTO;
using NZWalks.API.Repositories;
using NZWalks.API.CustomActionFilters;
using System.Text.Json;

namespace NZWalks.API.Controllers
{
	// https://localhost:<port>/api/regions
	[Route("api/[controller]")]
	[ApiController]
	public class RegionsController : ControllerBase
	{
		private readonly IRegionRepository _regionRepository;
		private readonly IMapper _mapper;
		private readonly ILogger<RegionsController> _logger;

		public RegionsController(
			IRegionRepository regionRepository, 
			IMapper mapper,
			ILogger<RegionsController> logger
		)
		{
			_regionRepository = regionRepository;
			_mapper = mapper;
			_logger = logger;
		}

		// GET ALL REGIONS
		// GET: https://localhost:port/api/regions
		[HttpGet]
		//[Authorize(Roles = "Reader")]
		public async Task<IActionResult> GetAll()
		{
			_logger.LogInformation("GetAllRegions action method was invoked.");

			// Get Data From Database - Domain Models
			var regionsDomain = await _regionRepository.GetAllAsync();

			_logger.LogInformation($"Finished GetAllRegions request with data: {JsonSerializer.Serialize(regionsDomain)}.");

			var regionsDto = _mapper.Map<List<RegionDto>>(regionsDomain);

			// Return DTOs
			return Ok(regionsDto);
		}

		// GET SINGLE REGION (Get Region by Id)
		// GET: https://localhost:port/api/regions/{id}
		[HttpGet]
		[Route("{id:Guid}")]
		//[Authorize(Roles = "Reader")]
		public async Task<IActionResult> GetById([FromRoute] Guid id)
		{
			//var region = dbContext.Regions.Find(id);
			// Get Region Domain Model From Database
			var regionDomain = await _regionRepository.GetByIdAsync(id);
			
			if (regionDomain == null)
			{
				return NotFound();
			}

			// Map/Convert Region Domain Model to Region DTO
			var regionDto = _mapper.Map<RegionDto>(regionDomain);

			// Return DTO back to client
			return Ok(regionDto);
		}

		// POST To Create New Region
		// POST: https://localhost:port/api/regions
		[HttpPost]
		//[Authorize(Roles = "Writer")]
		public async Task<IActionResult> Create([FromBody] AddRegionRequestDto addRegionRequestDto) 
		{
			// Map or Convert DTO to Domain Model
			var regionDomainModel = _mapper.Map<Region>(addRegionRequestDto);

			// Use Domain Model to create Region
			regionDomainModel = await _regionRepository.CreateAsync(regionDomainModel);

			// Map Domain model back to DTO
			var regionDto = _mapper.Map<RegionDto>(regionDomainModel);

			return CreatedAtAction(nameof(GetById), new { id = regionDomainModel.Id }, regionDto);
		}

		// Update Region
		// PUT: https://localhost:port/api/regions/{id}
		[HttpPut]
		[Route("{id:Guid}")]
		//[Authorize(Roles = "Writer")]
		public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] UpdateRegionRequestDto updateRegionRequestDto)
		{
			// Map DTO to Domain Model
			var regionDomainModel = _mapper.Map<Region>(updateRegionRequestDto);

			// Check if region exists
			regionDomainModel = await _regionRepository.UpdateAsync(id, regionDomainModel);
		
			if(regionDomainModel == null)
			{
				return NotFound();
			}

			// Convert Domain Model to DTO
			var regionDto = _mapper.Map<RegionDto>(regionDomainModel);

			return Ok(regionDto);
		}

		// Delete Region
		// DELETE: https://localhost:port/api/regions/{id}
		[HttpDelete]
		[Route("{id:Guid}")]
		//[Authorize(Roles = "Writer")]
		public async Task<IActionResult> Delete([FromRoute] Guid id)
		{
			var regionDomainModel = await _regionRepository.DeleteAsync(id);

			if(regionDomainModel == null)
			{
				return NotFound();
			}

			// return deleted Region back
			// map Domain Model to DTO
			var regionDto = _mapper.Map<RegionDto>(regionDomainModel);

			return Ok(regionDto);
		}
	}
}
