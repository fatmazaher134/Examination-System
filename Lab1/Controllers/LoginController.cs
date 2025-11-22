using ExaminationSystem.Helpers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ExaminationSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly UserService _userService;
        private readonly IConfiguration _configuration;
        public LoginController(UserService userService, IConfiguration configuration)
        {
            _userService = userService;
            _configuration = configuration;
        }

        [HttpPost]
        public async Task<ResponseViewModel<LoginViewModel>> Login( LoginViewModel loginViewModel)
        {
            var user = await _userService.Login(loginViewModel.UserName, loginViewModel.Password);
            if (user.ID == 0)
            {
                return ResponseViewModel<LoginViewModel>.Failure("Invalid username or password", ErrorCode.InvalidLogin);

            }

            var token = GenerateToken.Generate(user.ID, user.UserName, user.Role, _configuration);

            return ResponseViewModel<LoginViewModel>.Success(new LoginViewModel
            {
                UserName = user.UserName,
                Password = token
            });

        }
    }
}
