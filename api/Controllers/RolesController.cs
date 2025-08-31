using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using api.ViewModels.Account;

namespace api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")] 
[EnableRateLimiting("fixed")] 
public class RolesController(RoleManager<IdentityRole> roleManager) : ControllerBase
{
    private readonly RoleManager<IdentityRole> _roleManager = roleManager;

    [HttpPost()]
    public async Task<ActionResult> AddRole(RolePostViewModel model)
    {
        try
        {
            var roleExist = await _roleManager.RoleExistsAsync(model.RoleName);
            if (roleExist)
            {
                return BadRequest(new { success = false, message = $"Rollen {model.RoleName} existerar redan." });
            }

            var role = new IdentityRole { Name = model.RoleName, NormalizedName = model.RoleName.ToUpper() };
            var result = await _roleManager.CreateAsync(role);

            if (result.Succeeded)
            {
                return StatusCode(201, new { success = true, message = $"Rollen {model.RoleName} skapades." });
            }
            else
            {
                return BadRequest(new { success = false, message = "Kunde inte skapa rollen." });
            }
        }
        catch (Exception)
        {

            return StatusCode(500, new { success = false, message = "Ett oväntat fel uppstod." });
        }
    }
}