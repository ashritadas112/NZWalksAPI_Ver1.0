using Azure.Identity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using NZWalksAPI_Ver1._0.Models.DTO;
using NZWalksAPI_Ver1._0.Repository;

namespace NZWalksAPI_Ver1._0.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<IdentityUser> userManager;
        private readonly ITokenRepository tokenRepository;

        public AuthController(UserManager<IdentityUser> userManager, ITokenRepository tokenRepository)
        {
            this.userManager=userManager;
            this.tokenRepository = tokenRepository;
        }


        [HttpPost]
        [Route("Register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequestDto registerRequestDto)
        {
            var identityUser = new IdentityUser
            {
                UserName=registerRequestDto.Username,
                Email=registerRequestDto.Username
            };

            var identityResult = await userManager.CreateAsync(identityUser, registerRequestDto.Password);

            if(identityResult.Succeeded)
            {
                //Add roles to this User
                if(registerRequestDto.Roles!=null && registerRequestDto.Roles.Any())
                {
                    identityResult = await userManager.AddToRolesAsync(identityUser, registerRequestDto.Roles);
                    if(identityResult.Succeeded)
                    {
                        return Ok("User was Registered! Please Login.");
                    }
                }
            }
            return BadRequest("SomeThing went Wrong!");
        }

        [HttpPost]
        [Route("Login")]
        public async Task<IActionResult> LoginRequest([FromBody] LoginRequestDto loginRequestDto)
        {
            var usernm = await userManager.FindByEmailAsync(loginRequestDto.Username);
            if (usernm!=null)
            {
                var ChkPass=await userManager.CheckPasswordAsync(usernm, loginRequestDto.Password);
                if(ChkPass)
                {
                    //get all roles of username
                    var roles = await userManager.GetRolesAsync(usernm);
                    if(roles!=null)
                    {
                        var jwtToken = tokenRepository.CreateJwtToken(usernm, roles.ToList());

                        var response = new LoginResponseDto
                        {
                            JwtToken = jwtToken
                        };
                        return Ok(response);
                    }
                }
            }
            //else
            //{
                return BadRequest("UserName Incorrect!");
            //}
        }
    }
}
