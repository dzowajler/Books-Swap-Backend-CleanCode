using Books_Swap_Backend_CleanCode.ViewModels.UserModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Books_Swap.Application.UseCases.Authentication
{
    public interface IJwtTokenService
    {
        Task<TokenResponse> GenerateAccessTokenAsync(UserViewModel userViewModel, CancellationToken cancellationToken);
    }
}
