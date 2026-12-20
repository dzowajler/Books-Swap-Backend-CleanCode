using Books_Swap.Application.CQRS.Commands.UserCommands;
using Books_Swap.Application.CQRS.Handlers.CommandHandlers.AuthCommandHandlers.Interfaces;
using Books_Swap.Application.Interfaces;
using Books_Swap_Backend_CleanCode.ViewModels.UserModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Books_Swap.Application.CQRS.Handlers.CommandHandlers.AuthCommandHandlers
{
    public class RegisterCommandHandler : IRegisterCommandHandler
    {
        public IUserRepository _userRepository { get; set; }

        public RegisterCommandHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public Task<bool> HandleAsync(RegisterCommand registerCommand, CancellationToken cancellationToken)
        {
            return _userRepository.CreateUserAsync(registerCommand, cancellationToken);
        }
    }
}
