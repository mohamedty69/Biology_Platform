using BLL.DTOs;
using BLL.IServices;
using Microsoft.AspNetCore.Mvc;

namespace Biology_Platform.Controllers
{
    [ApiController]
    [Route("[Controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost]
        [Route("Register")]
        public async Task<IActionResult> Register(RegisterDto registerDto)
        {
            if(ModelState.IsValid) 
            {
                 var result =await _authService.RegisterAsync(registerDto);
                if (result.Succeeded)
                {
                    return Created();
                }
            }
            foreach (var error in ModelState)
                ModelState.AddModelError("Password", error.Key);
            return NotFound(ModelState);
        }
        [HttpPost]
        [Route("Login")]
        public async Task<IActionResult> Login(LoginDto loginDto)
        {
            if (ModelState.IsValid)
            {
                var result = await _authService.LoginAsync(loginDto);
                if (result.IsAuthenticated)
                    return Ok(result);
                return BadRequest(result);
            }
            foreach (var error in ModelState)
                ModelState.AddModelError("Password", error.Key);
            return NotFound(ModelState);
        }
    }
}
