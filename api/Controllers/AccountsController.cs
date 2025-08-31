using System.Security.Claims;
using Microsoft.AspNetCore.RateLimiting;
using api.Entities;
using api.Services;
using api.ViewModels.Account;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers;

[ApiController]
[Route("api/[controller]")]
[EnableRateLimiting("fixed")] 
public class AccountsController : ControllerBase
{
    private readonly UserManager<User> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly TokenService _tokenService;
    private readonly IAntiforgery _antiforgery; 

    public AccountsController(UserManager<User> userManager,
        RoleManager<IdentityRole> roleManager,
        TokenService tokenService,
        IAntiforgery antiforgery) 
    {
        _roleManager = roleManager;
        _tokenService = tokenService;
        _userManager = userManager;
        _antiforgery = antiforgery; 
    }

[HttpPost("register")]
public async Task<ActionResult> RegisterUser(RegisterUserViewModel model)
{
    var user = new User
    {
        UserName = model.UserName,
        Email = model.Email,
        FirstName = model.FirstName,
        LastName = model.LastName
    };

    var result = await _userManager.CreateAsync(user, model.Password);

    if (result.Succeeded)
    {
    
        await _userManager.AddToRoleAsync(user, "User");
        return StatusCode(201);
    }
    else
    {
     
        return BadRequest(new { success = false, errors = result.Errors });
    }
}

[HttpPost("registerwithrole")]
[Authorize(Roles = "Admin")]
public async Task<ActionResult> RegisterUserWithRole(RegisterUserWithRoleViewModel model)
{
    var roleExists = await _roleManager.RoleExistsAsync(model.RoleName);
    if (!roleExists)
    {
        return BadRequest(new { success = false, message = $"Rollen {model.RoleName} finns inte." });
    }

    var user = new User
    {
        UserName = model.Email,
        Email = model.Email,
        FirstName = model.FirstName,
        LastName = model.LastName,
    };

    var createResult = await _userManager.CreateAsync(user, model.Password);
    if (!createResult.Succeeded)
    {
        return BadRequest(new { success = false, message = "Kunde inte registrera användaren.", errors = createResult.Errors });
    }

    var addToRoleResult = await _userManager.AddToRoleAsync(user, model.RoleName);
    if (addToRoleResult.Succeeded)
    {
        return StatusCode(201, new { success = true, message = $"Användaren {user.UserName} skapades och lades till i rollen {model.RoleName}." });
    }
    else
    {
        return StatusCode(500, new { success = false, message = "Användaren skapades, men kunde inte tilldelas rollen." });
    }
}

    [HttpPost("login")]
    public async Task<ActionResult> LoginUser(LoginViewModel model)
    {
        if (string.IsNullOrEmpty(model.UserName))
        {
            return BadRequest("Användarnamn kan inte vara tomt.");
        }
        
        var user = await _userManager.FindByNameAsync(model.UserName);
        
        if (user is null || !await _userManager.CheckPasswordAsync(user, model.Password))
        {
            return Unauthorized(new { success = false, message = "Felaktigt användarnamn eller lösenord" });
        }


        return Ok(new { success = true, email = user.Email, token = await _tokenService.CreateToken(user) });
    }

    [HttpPost("changepassword")]
    [Authorize] 
    public async Task<ActionResult> ChangePassword(ChangePasswordViewModel model)
    {
        var userName = User.FindFirstValue(ClaimTypes.Name);
        var user = await _userManager.FindByNameAsync(model.UserName);

        if (user is null)
        {

            return BadRequest(new { success = false, message = "Användaren kunde inte hittas." });
        }

        var result = await _userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);

        if (result.Succeeded)
        {
            return StatusCode(201);
        }


        return BadRequest(new { success = false, errors = result.Errors.Select(e => e.Description) });
    }
    
    private async Task<User> AddUser(RegisterUserViewModel model)
    {
        model.UserName = model.Email;
        var user = new User
        {
            UserName = model.UserName,
            Email = model.Email,
            FirstName = model.FirstName,
            LastName = model.LastName,
        };

        var result = await _userManager.CreateAsync(user, model.Password);

        if (result.Succeeded)
        {
            return user;
        }

        
        throw new Exception(string.Join(", ", result.Errors.Select(e => e.Description)));
    }
}