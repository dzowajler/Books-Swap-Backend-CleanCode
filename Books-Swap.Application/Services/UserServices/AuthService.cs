using Books_Swap.Application.CQRS.Commands.UserCommands;
using Books_Swap.Application.CQRS.Handlers.CommandHandlers.AuthCommandHandlers;
using Books_Swap.Application.CQRS.Handlers.CommandHandlers.AuthCommandHandlers.Interfaces;
using Books_Swap.Application.Interfaces;
using Books_Swap.Application.UseCases.Authentication;
using Books_Swap_Backend_CleanCode.ViewModels.ApiModels;
using Books_Swap_Backend_CleanCode.ViewModels.UserModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Books_Swap.Application.UseCases.UserServices
{
    public class AuthService : IAuthService
    {
        private IJwtTokenService _jwtTokenService;
        private ILoginCommandHandler _loginCommandHandler;
        private IRegisterCommandHandler _registerCommandHandler;

        public AuthService(IUserRepository userRepository)
        {
            _jwtTokenService = new JwtTokenService();
            _loginCommandHandler = new LoginCommandHandler(userRepository);
            _registerCommandHandler = new RegisterCommandHandler(userRepository);
        }

        public async Task<ApiResponse> LoginUserAsync(LoginViewModel loginViewModel, CancellationToken cancellationToken)
        {
            var loginCommand = new LoginCommand()
            {
                EmailOrUsername = loginViewModel.EmailOrUsername,
                Password = loginViewModel.Password,
            };

            var user = await _loginCommandHandler.HandleAsync(loginCommand, cancellationToken);

            if (user == null)
                return new ApiError()
                {
                    Code = "401",
                    Message = "Unauthorized",
                    ProblemDetails = new List<string>() { "User wasn't found in database" }
                };

            var jwtToken = await _jwtTokenService.GenerateAccessTokenAsync(user, cancellationToken);
            
            return new ApiSuccess()
            {
                Code = "200",
                Message = "Succesfully logged in",
                ResponseData = jwtToken
            };
        }

        public async Task<ApiResponse> RegisterUserAsync(RegisterViewModel registerViewModel, CancellationToken cancellationToken)
        {
            var registerCommand = new RegisterCommand()
            {
                Email = registerViewModel.Email,
                Password = registerViewModel.Password,
                Name = registerViewModel.Name,
                Surname = registerViewModel.Surname,
                UserName = registerViewModel.UserName
            };

            var isUserSuccesfullyRegistered = await _registerCommandHandler.HandleAsync(registerCommand, cancellationToken);

            if (isUserSuccesfullyRegistered == false)
                return new ApiError()
                {
                    Code = "409",
                    Message = "User already exists",
                    ProblemDetails = new List<string>() { "User already exists in database" }
                };

            return new ApiSuccess()
            {
                Code = "201",
                Message = "User succesfully created"
            };
        }
    }
}
