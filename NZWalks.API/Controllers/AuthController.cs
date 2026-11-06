using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using NZWalks.API.Models.DTO;
using NZWalks.API.Repositories;

namespace NZWalks.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<IdentityUser> userManager;
        private readonly ITokenRepository tokenRepository;

        public AuthController(UserManager<IdentityUser> userManager, ITokenRepository tokenRepository)
        {
            this.userManager = userManager;
            this.tokenRepository = tokenRepository;
        }

        // POST: /api/auth/Register
        [HttpPost]
        [Route("Register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequestDto registerRequestDto)
        {
            var identityUser = new IdentityUser
            {
                UserName = registerRequestDto.Username,
                Email = registerRequestDto.Username
            };

            var identityResult = await userManager.CreateAsync(identityUser, registerRequestDto.Password);

            if (identityResult.Succeeded)
            {
                // Add Roles to this User
                if (registerRequestDto.Roles != null && registerRequestDto.Roles.Any())
                {
                    identityResult = await userManager.AddToRolesAsync(identityUser, registerRequestDto.Roles);

                    if (identityResult.Succeeded)
                    {
                        return Ok("User was registerd! Please login.");
                    }
                }
            }

            return BadRequest("Something went wrong");
        }

        // POST: /api/auth/Login
        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto loginRequestDto)
        {
            var identityUser = await userManager.FindByNameAsync(loginRequestDto.Username);

            if (identityUser != null)
            {
                if (await userManager.CheckPasswordAsync(identityUser, loginRequestDto.Password))
                {
                    // Get Roles for this user
                    var roles = await userManager.GetRolesAsync(identityUser);

                    if (roles != null)
                    {
                        // Create Token
                        var jwtToken = tokenRepository.CreateJwtToken(identityUser, roles.ToList());
                        return Ok(new LoginResponseDto { JwtToken = jwtToken});
                    }
                }
            }

            return BadRequest("Username or Password incorrect");
        }
    }
}
