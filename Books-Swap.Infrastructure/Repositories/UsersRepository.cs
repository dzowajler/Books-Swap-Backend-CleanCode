using Books_Swap.Application.CQRS.Commands.UserCommands;
using Books_Swap.Application.Interfaces;
using Books_Swap.Infrastructure.Persistence.DbContexts;
using Books_Swap.Infrastructure.Persistence.DbModels.UsersModels;
using Books_Swap_Backend_CleanCode.ViewModels.UserModels;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Books_Swap.Infrastructure.Repositories
{
    public class UsersRepository : IUserRepository
    {
        private BooksSwapDbContext _dbContext;

        public UsersRepository(BooksSwapDbContext booksSwapDbContext)
        {
            _dbContext = booksSwapDbContext;
        }

        public async Task<bool> CreateUserAsync(RegisterCommand registerCommand, CancellationToken cancellationToken)
        {
            var userAlreadyExists = await FindUserAsync( 
                new LoginCommand() {
                    EmailOrUsername = registerCommand.Email,
                    Password = registerCommand.Password 
                }, cancellationToken);

            if (userAlreadyExists == null)
            {
                _dbContext.Users.Add(new UserDb()
                {
                    Email = registerCommand.Email,
                    PasswordHash = registerCommand.Password,
                    Name = registerCommand.Name,
                    Surname = registerCommand.Surname,
                    UserName = registerCommand.UserName
                });

                await _dbContext.SaveChangesAsync(cancellationToken);

                return true;
            }

            else return false;
        }

        public async Task<UserViewModel> FindUserAsync(LoginCommand loginCommand, CancellationToken cancellationToken)
        {
            var user = await _dbContext.Users
                .Where(x => (x.UserName == loginCommand.EmailOrUsername || x.Email == loginCommand.EmailOrUsername)
                            && x.PasswordHash == loginCommand.Password)
                .FirstOrDefaultAsync();

            if (user == null)
                return null;

            else return new UserViewModel
            {
                Email = user.Email,
                UserId = user.UserId,
                Surname= user.Surname,
                UserName = user.UserName,
                Name = user.UserName
            };
        }
    }
}
