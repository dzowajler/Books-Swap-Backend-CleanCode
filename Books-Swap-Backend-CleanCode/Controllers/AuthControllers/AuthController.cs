using Books_Swap.Application.UseCases.UserServices;
using Books_Swap_Backend_CleanCode.ViewModels.ApiModels;
using Books_Swap_Backend_CleanCode.ViewModels.UserModels;
using Microsoft.AspNetCore.Mvc;

namespace Books_Swap_Backend_CleanCode.Controllers.AuthControllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private IAuthService _authService;
        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("/register")]
        public Task<ApiResponse> RegisterAsync([FromBody] RegisterViewModel registerViewModel, CancellationToken cancellationToken)
        {
            return _authService.RegisterUserAsync(registerViewModel, cancellationToken);
        }

        [HttpPost("/login")]
        public Task<ApiResponse> LoginAsync([FromBody] LoginViewModel loginViewModel, CancellationToken cancellationToken)
        {
            return _authService.LoginUserAsync(loginViewModel, cancellationToken);
        }
    }
}
