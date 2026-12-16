using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Books_Swap.Application.CQRS.Commands.UserCommands
{
    public class LoginCommand
    {
        public string EmailOrUsername { get; set; }
        public string Password { get; set; }
    }
}
