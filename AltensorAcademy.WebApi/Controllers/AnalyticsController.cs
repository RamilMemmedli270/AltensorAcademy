using AltensorAcademy.DAL.Data;
using AltensorAcademy.DAL.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AltensorAcademy.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AnalyticsController : ControllerBase
    {
        private readonly AppDbContext _dbContext;

        public AnalyticsController(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpPost("track")]
        [AllowAnonymous]
        public async Task<IActionResult> Track([FromBody] TrackPageVisitRequest? request, CancellationToken cancellationToken)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Path))
                return BadRequest(new { ok = false });

            var cleanPath = request.Path.Trim();
            if (cleanPath.Length > 300) cleanPath = cleanPath[..300];

            // Admin panel visits should not inflate public traffic stats
            if (cleanPath.Contains("admin.html", StringComparison.OrdinalIgnoreCase))
                return Ok(new { ok = true, ignored = true });

            var visitorId = string.IsNullOrWhiteSpace(request.VisitorId)
                ? Guid.NewGuid().ToString("N")
                : request.VisitorId.Trim();
            if (visitorId.Length > 64) visitorId = visitorId[..64];

            var userAgent = Request.Headers.UserAgent.ToString();
            if (userAgent.Length > 400) userAgent = userAgent[..400];

            var visit = new PageVisit
            {
                Path = cleanPath,
                PageTitle = Truncate(request.PageTitle, 200),
                VisitorId = visitorId,
                CourseId = request.CourseId,
                CourseName = Truncate(request.CourseName, 200),
                Referrer = Truncate(request.Referrer, 500),
                UserAgent = string.IsNullOrWhiteSpace(userAgent) ? null : userAgent,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow
            };

            await _dbContext.PageVisits.AddAsync(visit, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return Ok(new { ok = true });
        }

        private static string? Truncate(string? value, int maxLength)
        {
            if (string.IsNullOrWhiteSpace(value)) return null;
            var trimmed = value.Trim();
            return trimmed.Length > maxLength ? trimmed[..maxLength] : trimmed;
        }

        public class TrackPageVisitRequest
        {
            public string Path { get; set; } = string.Empty;
            public string? PageTitle { get; set; }
            public string? VisitorId { get; set; }
            public int? CourseId { get; set; }
            public string? CourseName { get; set; }
            public string? Referrer { get; set; }
        }
    }
}
