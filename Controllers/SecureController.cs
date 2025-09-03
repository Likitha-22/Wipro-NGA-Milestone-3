using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SecureAuthAPI.Controllers
{
    [ApiController]
    [Route("api")]
    public class SecureController : ControllerBase
    {
        [Authorize]
        [HttpGet("secure-data")]
        public IActionResult SecureData()
        {
            return Ok(new
            {
                message = "Secure data accessed successfully.",
                data = new { user_id = User.Identity?.Name, secure_info = "This is some sensitive user data." }
            });
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("admin/dashboard")]
        public IActionResult AdminDashboard()
        {
            return Ok(new { message = "Welcome Admin, this is your dashboard." });
        }
    }
}
