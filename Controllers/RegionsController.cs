using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Http.Headers;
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
            var region = _dbcontext.Regions.ToList();
            return Ok(region);
        }

        [HttpGet("{id:guid}")]
        public IActionResult GetAllRegion(Guid id)
        {
            //WE CAN use Find only for Primary Key
            // var region = _dbcontext.Regions.Find(id);
            // var region = _dbcontext.Regions.FirstOrDefault(x => x.id == id);
            var region = _dbcontext.Regions.Where(x => x.id == id);
            if (region == null)
            {
                return NotFound();
            }
            return Ok(region);
        }
    }
}