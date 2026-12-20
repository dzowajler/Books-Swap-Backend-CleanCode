using Books_Swap.Application.CQRS.Commands.UserCommands;
using Books_Swap_Backend_CleanCode.ViewModels.UserModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Books_Swap.Application.CQRS.Handlers.CommandHandlers.AuthCommandHandlers.Interfaces
{
    public interface IRegisterCommandHandler
    {
        Task<bool> HandleAsync(RegisterCommand registerCommand, CancellationToken cancellationToken);
    }
}
