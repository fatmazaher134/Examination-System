namespace ExaminationSystem.DTO.UserDTO
{
    public class UserProfile : Profile
    {
        public UserProfile() {
            CreateMap<User, UserLoginDTO>().ReverseMap();
        }
    }
}
