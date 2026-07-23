using SmartDairy.DTO;


namespace SmartDairy.Interface
{
    public interface IAuthService
    {
        Task<string> Register(UserRegisterDTO dto);
        Task<string?> Login(LoginDTO dto);
    }
}