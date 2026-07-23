using SmartDairy.DTO;
using SmartDairy.Interface;

namespace SmartDairy.Service
{
    public class AuthService : IAuthService
    {
        private readonly IAuthRepository _authRepository;

        public AuthService(IAuthRepository authRepository)
        {
            _authRepository = authRepository;
        }


        public async Task<string> Register(UserRegisterDTO dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            return await _authRepository.Register(dto);
        }


        public async Task<string?> Login(LoginDTO dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            return await _authRepository.Login(dto);
        }
    }
}