using System.ComponentModel.DataAnnotations;

namespace Books_Swap_Backend_CleanCode.ViewModels.UserModels
{
    public class UserViewModel
    {
        public int UserId { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
    }
}
