namespace Api_Layer.Controllers.Users
{

   public class RegisterUserDto
    {
        public string Username { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string Icon { get; set; } = null!;

        
    }
  
    public class UpdateEmailDto
    {
        public int Id { get; set; }
        public string Password { get; set; } = null!;
        public string NewEmail { get; set; } = null!;
    }

    public class UpdatePasswordDto
    {
        public int Id { get; set; }
        public string OldPassword { get; set; } = null!;
        public string NewPassword { get; set; } = null!;
    }

    public class UpdateUsernameDto
    {
        public int Id { get; set; }
        public string Password { get; set; } = null!;
        public string NewUsername { get; set; } = null!;
    }

    public class UpdateIconDto
    {
        public int Id { get; set; }
        public string Icon { get; set; } = null!;
    }
    public class LoginDto
    {
        public string Username { get; set; } = null!;
        public string Password { get; set; } = null!;
    }

}
