using Microsoft.AspNetCore.Mvc;
using AlunosApi.Models;
using AlunosApi.Services;

namespace AlunosApi.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        [HttpPost("login")]
        public IActionResult Login([FromBody] UserLogin model)
        {
            if (model.Email == "admin@admin.com" && model.Senha == "123456")
            {
                var token = TokenService.GenerateToken(model.Email);
                return Ok(new { token });
            }

            return Unauthorized("Credenciais inválidas");
        }
    }
}
