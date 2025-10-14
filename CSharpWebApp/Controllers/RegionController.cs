using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using WebAppAPI.Models.Domain;
using WebAppAPI.Models.DTO.Region;
using WebAppAPI.Repository.Interface;
using WebAppAPI.Repository.Enum;

namespace WebAppAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class RegionController(IRegionRepository  regionRepository, IMapper mapper) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var regions =  await regionRepository.GetAllAsync();
        
        // var regionsDto = new List<GetRegionDto>();
        // foreach (var region in regions)
        // {
        //     regionsDto.Add(new GetRegionDto()
        //     {
        //         Id = region.Id,
        //         Code = region.Code,
        //         Name = region.Name,
        //         RegionImageUrl = region.RegionImageUrl
        //     });
        // }
        
        var regionsDto = mapper.Map<List<GetRegionDto>>(regions);
        if (regionsDto.Count == 0) return NotFound();
        
        return Ok(regionsDto);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById([FromRoute] Guid id)
    {
        var region = await regionRepository.GetByIdAsync(id);
        if (region == null) return NotFound();
        
        // Map Domain Model to DTO
        // var regionsDto = new GetRegionDto
        // {
        //     Id = region.Id,
        //     Code = region.Code,
        //     Name = region.Name,
        //     RegionImageUrl = region.RegionImageUrl
        // };

        return Ok(mapper.Map<GetRegionDto>(region));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] PostRegionDto regionRequest)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        
        // Convert DTO to Domain Model
        // var region = new Region
        // {
        //     Code = regionRequest.Code,
        //     Name = regionRequest.Name,
        //     RegionImageUrl = regionRequest.RegionImageUrl,
        // };
        
        // Use Domain Model to Create a Region
        
        var region = mapper.Map<Region>(regionRequest);
        
        var result = await regionRepository.CreateAsync(region);
        
        switch (result.Status)
        {
            case ResponseStatus.NotFound:
                return NotFound();
            case ResponseStatus.Exist:
                return BadRequest($"Region with this {result.Region?.Code} already exists");
            case ResponseStatus.Success:

                // Map Domain Model back to DTO
                // var regionDto = new GetRegionDto
                // {
                //     Id = result.Region!.Id,
                //     Code = result.Region.Code,
                //     Name = result.Region.Name,
                //     RegionImageUrl = result.Region.RegionImageUrl
                // };

                var regionDto = mapper.Map<GetRegionDto>(result.Region);
                return CreatedAtAction(nameof(GetById), new { id = regionDto.Id }, regionDto);
            default:
                return StatusCode(500);
        }
    }
    
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] PutRegionDto updatingRequestDto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        
        // Convert DTO to Domain Model
        // var regionDomainModel = new Region
        // {
        //     Code = updatingRequestDto.Code,
        //     Name = updatingRequestDto.Name,
        //     RegionImageUrl = updatingRequestDto.RegionImageUrl,
        // };
        
        var regionDomainModel = mapper.Map<Region>(updatingRequestDto);
        
        regionDomainModel = await regionRepository.UpdateAsync(id, regionDomainModel);
        if (regionDomainModel == null) return NotFound();
        
        // Convert Domain Model back to DTO
        // var regionDto = new GetRegionDto
        // {
        //     Id = regionDomainModel.Id,
        //     Code = regionDomainModel.Code,
        //     Name = regionDomainModel.Name,
        //     RegionImageUrl = regionDomainModel.RegionImageUrl
        // };
        
        return Ok(mapper.Map<GetRegionDto>(regionDomainModel));
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete([FromRoute] Guid id)
    {
        var result = await regionRepository.DeleteAsync(id);
        switch (result.Status)
        {
            case ResponseStatus.NotFound:
                return NotFound();
            case ResponseStatus.InUse:
                return BadRequest("Region is used in one or more walks");
            case ResponseStatus.Success:
                return Ok(mapper.Map<GetRegionDto>(result.Region));
            default:
                return StatusCode(500);
        }
    }
};
