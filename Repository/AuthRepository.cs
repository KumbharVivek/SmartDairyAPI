using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SmartDairy.Context;
using SmartDairy.DTO;
using SmartDairy.Interface;
using SmartDairy.Models;
using SmartDairy.Services;

namespace SmartDairy.Repository
{
    public class AuthRepository : IAuthRepository
    {
        private readonly SmartContext _context;
        private readonly IPasswordHasher<User> _passwordHasher;
        private readonly JwtService _jwtService;

        public AuthRepository(
            SmartContext context,
            IPasswordHasher<User> passwordHasher,
            JwtService jwtService)
        {
            _context = context;
            _passwordHasher = passwordHasher;
            _jwtService = jwtService;
        }


        // =========================
        // Register User
        // =========================

        public async Task<string> Register(UserRegisterDTO dto)
        {
            var exists = await _context.Users
                .FirstOrDefaultAsync(x =>
                    x.Email.ToLower() == dto.Email.ToLower());

            if (exists != null)
            {
                return "Email already exists.";
            }


            var user = new User
            {
                FullName = dto.FullName,
                Email = dto.Email,

                // Security purpose
                // User cannot create Admin account
                Role = "Operator"
            };


            user.PasswordHash =
                _passwordHasher.HashPassword(
                    user,
                    dto.Password
                );


            await _context.Users.AddAsync(user);

            await _context.SaveChangesAsync();


            return "User Registered Successfully";
        }



        // =========================
        // Login User
        // =========================

        public async Task<string> Login(LoginDTO dto)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(x =>
                    x.Email.ToLower() == dto.Email.ToLower());


            if (user == null)
            {
                return "Invalid Email or Password";
            }


            var passwordResult =
                _passwordHasher.VerifyHashedPassword(
                    user,
                    user.PasswordHash,
                    dto.Password
                );


            if (passwordResult == PasswordVerificationResult.Failed)
            {
                return "Invalid Email or Password";
            }


            // Generate JWT Token
            var token = _jwtService.GenerateToken(user);


            return token;
        }
    }
}