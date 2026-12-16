using Books_Swap.Application.CQRS.Commands.UserCommands;
using Books_Swap_Backend_CleanCode.ViewModels.UserModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Books_Swap.Application.Interfaces
{
    public interface IUserRepository
    {
        Task<bool> CreateUserAsync(RegisterCommand registerCommand, CancellationToken cancellationToken);
        Task<UserViewModel> FindUserAsync(LoginCommand loginCommand, CancellationToken cancellationToken);
    }
}
