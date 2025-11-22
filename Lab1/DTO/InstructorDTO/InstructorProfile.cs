namespace ExaminationSystem.DTO.InstructorDTO
{
    public class InstructorProfile : Profile
    {
        public InstructorProfile() {
            CreateMap<GetInstructorInfoDTO, GetInstuctorInfoViewModel>().ReverseMap();
            CreateMap<ExaminationSystem.Models.Instructor, GetInstructorInfoDTO>()
                    .ForMember(dst => dst.Name, opt => opt.MapFrom(scr => scr.UserName))
                    .ReverseMap();
            CreateMap<ExaminationSystem.Models.Instructor, GetAllInstructorsDTO>()
                    .ForMember(dst => dst.Name, opt => opt.MapFrom(scr => scr.UserName))
                    .ReverseMap();
            CreateMap<UpdateInstructorViewModel, UpdateInstructorDTO>();
            CreateMap<CreateInstructorViewModel, CreateInstructorDTO>();
            CreateMap<CreateInstructorDTO, Instructor>()
                    .ForMember(dst => dst.UserName, opt => opt.MapFrom(scr => scr.Name))
                    .ForMember(dst => dst.PasswordHash, opt => opt.MapFrom(scr => scr.Password))
                    .ReverseMap();
            CreateMap<UpdateInstructorDTO, Instructor>()
                    .ForMember(dst => dst.UserName, opt => opt.MapFrom(scr => scr.Name))
                    .ForMember(dst => dst.PasswordHash, opt => opt.MapFrom(scr => scr.Password))
                    .ReverseMap();

            CreateMap<GetAllInstructorsDTO, GetAllInstructorsViewModels>().ReverseMap();
        }
    } 
}
