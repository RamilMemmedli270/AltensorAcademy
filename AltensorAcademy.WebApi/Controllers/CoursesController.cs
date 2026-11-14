using AltensorAcademy.BLL.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AltensorAcademy.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CoursesController : ControllerBase
    {
        private readonly ICourseService _courseService;

        public CoursesController(ICourseService courseService)
        {
            _courseService = courseService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var courses = await _courseService.GetAllActiveCoursesAsync(cancellationToken);
            return Ok(courses);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            var course = await _courseService.GetActiveCourseByIdAsync(id, cancellationToken);
            if (course == null)
                return NotFound(new { message = "Kurs tapılmadı." });

            return Ok(course);
        }
    }
}
