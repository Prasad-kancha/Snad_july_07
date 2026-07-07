using EmployeeAuthSystem.API.DTOs;
using EmployeeAuthSystem.API.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeAuthSystem.API.Controllers
{
    [Route("api/auth/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService=authService;
        }
        [HttpPost("Register")]
        public async Task<IActionResult> Register(RegisterRequestDto dto)
        {
           if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response =await _authService.RegisterAsync(dto);
                return Created(string.Empty, response);

            }catch(Exception ex)
            {
                return BadRequest(new
                {
                     ex.Message
                });
            }
        }
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequestDto request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _authService.LoginAsync(request);
                return Ok(response);
            }
            catch(Exception ex)
            {
                return BadRequest(new
                {
                     ex.Message
                });
            }
        }
    }
}
