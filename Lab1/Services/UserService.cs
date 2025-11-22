using ExaminationSystem.DTO.UserDTO;

namespace ExaminationSystem.Services
{
    public class UserService
    {
        private readonly GenericRepository<User> _userRepository;
        public UserService(GenericRepository<User> userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<UserLoginDTO> Login (string userName, string password)
        {
            User user = await _userRepository.FindAsync(u => u.UserName == userName && u.PasswordHash == password);
            if (user == null)
            {
                return new UserLoginDTO { ID = 0, Role = Role.None};
            }
            return new UserLoginDTO
            {
                ID = user.ID,
                UserName = user.UserName,
                Role = user.Role
            };
        }
    }
}
