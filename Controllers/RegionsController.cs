using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NZWalks.API.Data;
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
            var region = new List<Region>();
            var Region1 = new Region();
            Region1.Code = "AKL";
            Region1.id = Guid.NewGuid();
            Region1.Name = "Akland Region";
            Region1.RegionImageUrl = "https://picsum.photos/id/1018/800/600";

            var Region2 = new Region()
            {
                Code = "WCL",
                id = Guid.NewGuid(),
                Name = "Wicked Land",
                RegionImageUrl = "https://picsum.photos/id/1015/800/600"
            };

            region.Add(Region1);
            region.Add(Region2);
            return Ok(region);

        }
    }
}