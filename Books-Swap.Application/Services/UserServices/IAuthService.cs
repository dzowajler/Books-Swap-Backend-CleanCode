using Books_Swap_Backend_CleanCode.ViewModels.ApiModels;
using Books_Swap_Backend_CleanCode.ViewModels.UserModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Books_Swap.Application.UseCases.UserServices
{
    public interface IAuthService
    {
        Task<ApiResponse> LoginUserAsync(LoginViewModel loginViewModel, CancellationToken cancellationToken);
        Task<ApiResponse> RegisterUserAsync(RegisterViewModel registerViewModel, CancellationToken cancellationToken);
    }
}
