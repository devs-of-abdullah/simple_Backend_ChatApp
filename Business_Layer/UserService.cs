using Microsoft.EntityFrameworkCore;
using Data_Layer.Entities;
        
    public class UserService
    {

        private readonly AppDbContext _context;
        public UserService(AppDbContext context)
        {
            _context = context;
        }
       public class OperationResult
        {
            public bool Success { get; set; }
           public string? Message { get; set; }

            public static OperationResult Ok(string message) => new() { Success = true, Message = message };
            public static OperationResult Fail(string message) => new() { Success = false, Message = message };
        }

       public async Task<OperationResult> AddUserAsync(string username, string email, string plainPassword, string icon)
        {
            try
            {
                if (await _context.Users.AnyAsync(u => u.Username == username))
                    return OperationResult.Fail("Username already exists");

                if (await _context.Users.AnyAsync(u => u.Email == email))
                    return OperationResult.Fail("Email already exists");

                var user = new User
                {
                    Username = username,
                    Email = email,
                    PasswordHash = PasswordHelper.HashPassword(plainPassword),
                    Icon = icon
                };

                await _context.Users.AddAsync(user);
                await _context.SaveChangesAsync();

                return OperationResult.Ok($"User '{username}' created successfully");
            }
            catch
            {
                return OperationResult.Fail("Something went wrong while creating the user");
            }
        }
        public async Task<OperationResult> UpdateEmailAsync(int id, string plainPassword, string newEmail)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == id);

            if (user == null || !PasswordHelper.VerifyPassword(plainPassword, user.PasswordHash))
                return OperationResult.Fail("User not found or password incorrect");

            if (await _context.Users.AnyAsync(u => u.Email.ToLower() == newEmail.ToLower()))
                return OperationResult.Fail("Email already exists");

            user.Email = newEmail;
            await _context.SaveChangesAsync();

            return OperationResult.Ok("Email updated successfully");
        }

        public async Task<OperationResult> UpdateUsernameAsync(int id, string plainPassword, string newUsername)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == id);

            if (user == null || !PasswordHelper.VerifyPassword(plainPassword, user.PasswordHash))
                return OperationResult.Fail("User not found or password incorrect");

            if (await _context.Users.AnyAsync(u => u.Username == newUsername))
                return OperationResult.Fail("Username already exists");

            user.Username = newUsername;
            await _context.SaveChangesAsync();

            return OperationResult.Ok("Username updated successfully");
        }

        public async Task<OperationResult> UpdatePasswordAsync(int id, string oldPlainPassword, string newPlainPassword)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == id);

            if (user == null || !PasswordHelper.VerifyPassword(oldPlainPassword, user.PasswordHash))
                return OperationResult.Fail("User not found or old password incorrect");

            user.PasswordHash = PasswordHelper.HashPassword(newPlainPassword);
            await _context.SaveChangesAsync();

            return OperationResult.Ok("Password updated successfully");
        }

        public async Task<OperationResult> UpdateIconAsync(int id, string icon)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == id);

            if (user == null)
                return OperationResult.Fail("User not found");

            user.Icon = icon;
            await _context.SaveChangesAsync();

            return OperationResult.Ok("Icon updated successfully");
        }

        public async Task<User?> ValidateLoginAsync(string username, string plainPassword)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == username);
            if (user == null) return null;

            return PasswordHelper.VerifyPassword(plainPassword, user.PasswordHash) ? user : null;
        }


    }


