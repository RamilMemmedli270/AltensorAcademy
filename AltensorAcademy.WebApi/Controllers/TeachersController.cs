using AltensorAcademy.BLL.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AltensorAcademy.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TeachersController : ControllerBase
    {
        private readonly ITeacherService _teacherService;

        public TeachersController(ITeacherService teacherService)
        {
            _teacherService = teacherService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var teachers = await _teacherService.GetAllActiveTeachersAsync(cancellationToken);
            return Ok(teachers);
        }
    }
}
