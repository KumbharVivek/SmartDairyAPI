using SmartDairy.DTO;

using SmartDairy.Entities;

namespace SmartDairy.Interface
{
    public interface IAuthRepository
    {
        Task<string> Register(UserRegisterDTO dto);
        Task<string?> Login(LoginDTO dto);
    }
}