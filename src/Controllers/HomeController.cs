using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using UnifierGISModule.Models;
using UnifierGISModule.Services;

namespace UnifierGISModule.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly UserService    _users;
        private readonly GisApiService  _gisApi;
        private readonly CookieConfig   _cookieCfg;
        private readonly ILogger<HomeController> _logger;

        public HomeController(
            UserService   users,
            GisApiService gisApi,
            CookieConfig  cookieCfg,
            ILogger<HomeController> logger)
        {
            _users     = users;
            _gisApi    = gisApi;
            _cookieCfg = cookieCfg;
            _logger    = logger;
        }

        public IActionResult Index()
        {
            var username = User.FindFirst(ClaimTypes.Name)?.Value ?? "";
            var user     = _users.GetUser(username);
            if (user == null) return RedirectToAction("Login", "Account");

            return View(new DashboardViewModel
            {
                DisplayName      = user.DisplayName,
                Email            = user.Email,
                Department       = user.Department,
                Role             = user.Role,
                UserType         = user.UserType,
                AssignedProjects = user.AssignedProjects,
                Projects         = _users.GetUserProjects(user),
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> OpenMap(string projectId)
        {
            var username = User.FindFirst(ClaimTypes.Name)?.Value ?? "";
            var user     = _users.GetUser(username);

            if (user == null)
                return Json(new { success = false, error = "Session expired. Please log in again." });

            if (!user.AssignedProjects.Contains(projectId))
                return Json(new { success = false, error = "You do not have access to this project." });

            var correlationId = Guid.NewGuid().ToString();
            var request = new GisExchangeRequest
            {
                UserDetails = new GisUserDetails
                {
                    DisplayName = user.DisplayName,
                    Email       = user.Email,
                    Department  = user.Department,
                    UnifierRole = user.Role,
                },
                ProjectId        = projectId,
                AssignedProjects = user.AssignedProjects,
                UserType         = UserService.GetUserType(user.Role),
                WorkflowStep     = "unifier_map_viewer",
            };

            var result = await _gisApi.ExchangeTokenAsync(request, correlationId);
            if (result == null)
                return Json(new { success = false, error = "GIS API unavailable. Please try again." });

            // Set cookie server-side — HttpOnly so JS cannot read it
            Response.Cookies.Append(_cookieCfg.Name, result.EncryptedPayload, new CookieOptions
            {
                Domain   = _cookieCfg.Domain,
                Path     = "/",
                Secure   = true,
                HttpOnly = true,
                SameSite = SameSiteMode.None,
                MaxAge   = TimeSpan.FromSeconds(result.CookieConfig.MaxAge),
            });

            _logger.LogInformation("Map opened: {User} project {Project}", user.Email, projectId);

            return Json(new
            {
                success       = true,
                experienceUrl = result.ExperienceUrl,
                expiresAt     = result.ExpiresAt,
                correlationId,
            });
        }

        [AllowAnonymous]
        public async Task<IActionResult> Health()
        {
            var gisOk = await _gisApi.HealthCheckAsync();
            return Json(new
            {
                status    = "healthy",
                service   = "UnifierGISModule",
                gisApi    = gisOk ? "reachable" : "unreachable",
                timestamp = DateTime.UtcNow,
            });
        }
    }
}
