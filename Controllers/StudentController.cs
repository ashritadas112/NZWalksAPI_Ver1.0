using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace NZWalksAPI_Ver1._0.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAllStudents()
        {
            string[] StudentName = new string[]
            {
                "Rohan",
                "Mohan",
                "Juli",
                "Samer",
                "Kanika"
            };
            return Ok(StudentName);
        }
    }
}

