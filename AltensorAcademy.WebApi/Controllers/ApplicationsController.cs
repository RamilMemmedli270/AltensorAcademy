using AltensorAcademy.BLL.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Security.Claims;

namespace AltensorAcademy.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ApplicationsController : ControllerBase
    {
        private readonly ICourseApplicationService _applicationService;

        public ApplicationsController(ICourseApplicationService applicationService)
        {
            _applicationService = applicationService;
        }

        [EnableRateLimiting("ApplyPolicy")]
        [HttpPost("apply/{courseId:int}")]
        public async Task<IActionResult> Apply(int courseId, CancellationToken cancellationToken)
        {
            if (courseId <= 0)
                return BadRequest(new { succeeded = false, message = "Yanlış kurs seçimi." });

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized(new { succeeded = false, message = "Müraciət etmək üçün hesabınıza daxil olun." });

            var (succeeded, message) = await _applicationService.ApplyToCourseAsync(userId, courseId, cancellationToken);
            if (!succeeded)
                return BadRequest(new { succeeded = false, message });

            return Ok(new { succeeded = true, message });
        }

        [HttpGet("my")]
        public async Task<IActionResult> GetMyApplications(CancellationToken cancellationToken)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var list = await _applicationService.GetUserApplicationsAsync(userId, cancellationToken);
            return Ok(list);
        }
    }
}
