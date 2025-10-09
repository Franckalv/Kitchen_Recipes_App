using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Kitchen_Recipes_App.Models;

namespace Kitchen_Recipes_App.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<Usuario> _userManager;

        public AuthController(UserManager<Usuario> userManager)
        {
            _userManager = userManager;
        }

        public class RegisterRequest
        {
            public string Email { get; set; } = string.Empty;
            public string Password { get; set; } = string.Empty;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            var user = new Usuario { UserName = request.Email, Email = request.Email };
            var result = await _userManager.CreateAsync(user, request.Password);

            if (!result.Succeeded)
                return BadRequest(result.Errors);

            // Asignar el rol "Usuario" inmediatamente
            await _userManager.AddToRoleAsync(user, "Usuario");

            return Ok("Usuario registrado y rol asignado.");
        }

        [HttpPost("make-admin")]
        public async Task<IActionResult> MakeAdmin([FromBody] string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
                return NotFound("Usuario no encontrado.");

            if (await _userManager.IsInRoleAsync(user, "Admin"))
                return BadRequest("El usuario ya es administrador.");

            await _userManager.AddToRoleAsync(user, "Admin");
            return Ok("Rol de administrador asignado.");
        }
    }
}