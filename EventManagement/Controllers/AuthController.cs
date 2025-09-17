using EventManagement.Models;
using EventManagement.Models.DTOs;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace EventManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly ILogger<AuthController> logger;
        private readonly UserManager<AppUser> userManager;
        private readonly SignInManager<AppUser> signInManager;

        public AuthController(UserManager<AppUser> userManager,SignInManager<AppUser> signInManager,ILogger<AuthController> logger)
        {
            this.userManager = userManager;
            this.signInManager = signInManager;
            this.logger = logger;
        }

        [HttpPost("logout")]
        public async Task<IActionResult> LogoutAsync()
        {
            if (User.Identity is not null && User.Identity.IsAuthenticated)
            {
                await signInManager.SignOutAsync();

                logger.Log(LogLevel.Information, $"User logged out");
                return Ok();
            }


            return Unauthorized();
        }
        [HttpPost("login")]
        public async Task<IActionResult> LoginAsync(LoginDTO loginDTO)
        {
            //No need for model validation, ApiController already does it
            
            if(User.Identity is not null && User.Identity.IsAuthenticated){
                //Already logged in, go to list
                logger.Log(LogLevel.Information, $"User already logged in");
                return RedirectToAction("GetEvents","Events");   
            }

            var usr = await userManager.FindByEmailAsync(loginDTO.Email);

            if(usr is null)
            {
                logger.Log(LogLevel.Error, $"User {loginDTO.Email} not found");
                return Unauthorized("Invalid login attempt");
            }
            var login = await signInManager.PasswordSignInAsync(usr, loginDTO.Password,true,false);


            if(login.Succeeded)
            {
                logger.Log(LogLevel.Information, $"User logged in : {usr.Email}");
                return Ok();
            } else
            {
                return Unauthorized("Invalid login attempt");
            }

        }
    }
}
