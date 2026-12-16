using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Logging;
using NZWalks.API.Data;
using NZWalks.API.Dto;
using NZWalks.API.Models.Domain;

namespace NZWalks.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RegionsController : Controller
    {
        private readonly NZWalksDBContext _dbcontext;
        public RegionsController(NZWalksDBContext dBContext)
        {
            this._dbcontext = dBContext;
        }
        [HttpGet]
        public IActionResult GetAllRegion()
        {
            var regions = _dbcontext.Regions.ToList();
            var regionDto = new List<RegionDTO>();
            foreach (var region in regions)
            {
                regionDto.Add(new RegionDTO
                {
                    id = region.id,
                    Code = region.Code,
                    Name = region.Name,
                    RegionImageUrl = region.RegionImageUrl
                });
            }
            return Ok(regionDto);
        }

        [HttpGet("{id:guid}")]
        public IActionResult GetRegionById(Guid id)
        {
            //WE CAN use Find only for Primary Key
            // var region = _dbcontext.Regions.Find(id);
            var region = _dbcontext.Regions.FirstOrDefault(x => x.id == id);
            // just to show you how where works as id is a GUID it won't be assigned to more than one
            //var region = _dbcontext.Regions.Where(x => x.id == id);
            if (region == null)
            {
                return NotFound();
            }
            return Ok(region);
        }
        [HttpPost]
        public IActionResult CreateNewRegion([FromBody] AddRegionDTO addRegionDto)
        {
            var newregion = new Region()
            {
                Code = addRegionDto.Code,
                Name = addRegionDto.Name,
                RegionImageUrl = addRegionDto.RegionImageUrl
            };
            _dbcontext.Regions.Add(newregion);
            _dbcontext.SaveChanges();

            var regiontosend = new RegionDTO()
            {
                id = newregion.id,
                Name = newregion.Name,
                Code = newregion.Code,
                RegionImageUrl = newregion.RegionImageUrl
            };
            return CreatedAtAction(nameof(GetRegionById), new { id = newregion.id }, regiontosend);
        }
        [HttpPut]
        [Route("/{id:Guid}")]
        public IActionResult UpdateRegion(Guid id, [FromBody] UpdateRegionDTO inputregion)
        {
            var regionModel = _dbcontext.Regions.FirstOrDefault(x => x.id == id);
            if (regionModel is null)
            {
                return NotFound();
            }
            regionModel.Name = inputregion.Name;
            regionModel.Code = inputregion.Code;
            regionModel.RegionImageUrl = inputregion.RegionImageUrl;
            _dbcontext.SaveChanges();
            return Ok(regionModel);

        }
        [HttpDelete("/{id:guid}")]
        public IActionResult Deletebyid([FromRoute] Guid id)
        {
            var RegionModel = _dbcontext.Regions.Find(id);
            if (RegionModel is null)
            {
                return NotFound();
            }
            _dbcontext.Regions.Remove(RegionModel);
            _dbcontext.SaveChanges();
            return NoContent();
        }
    }

}