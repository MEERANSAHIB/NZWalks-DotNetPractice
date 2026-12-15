using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace NZWalks.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        [HttpGet ("/GetAllStudents")]
        public IActionResult GetStudents()
        {
            List<string> students = ["meeran", "sahib", "miskeen", "Abdullah" ];
            return Ok(students);
        }
        
    }
}
