using Ecommerce.Core.DTO;
using Ecommerce.Core.ServiceContracts;
using Ecommerce.Core.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUsersService _usersService;

        public UsersController(IUsersService usersService)
        {
           _usersService = usersService;
        }
        [HttpGet("login")]
        public async Task<IActionResult> Login(LoginRequest loginRequest)
        {
            if (loginRequest == null)
            {
                return BadRequest("Invalid login request.");
            }

            AuthenticationResponse? authenticationResponse = await _usersService.Login(loginRequest);

            if (authenticationResponse == null || !authenticationResponse.Success)
            {
                return Unauthorized("Invalid email or password.");
            }

            return Ok(authenticationResponse);
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequest registerRequest)
        {
            if (registerRequest == null)
            {
                return BadRequest("Invalid register request.");
            }
            AuthenticationResponse? authenticationResponse = await _usersService.Register(registerRequest);
            if (authenticationResponse == null || !authenticationResponse.Success)
            {
                return BadRequest("User registration failed.");
            }
            return Ok(authenticationResponse);
        }
    }
}
