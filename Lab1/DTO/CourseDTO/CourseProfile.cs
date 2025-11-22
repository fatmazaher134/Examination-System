
namespace ExaminationSystem.DTO.CourseDTO
{
    public class CourseProfile : Profile
    {
        public CourseProfile()
        {
            CreateMap<ExaminationSystem.Models.Course, GetAllCoursesDTO>();
            CreateMap<GetAllCoursesViewModel, GetAllCoursesDTO>().ReverseMap();
            CreateMap<ExaminationSystem.Models.Course, CourseInfoDTO>().ReverseMap();
            CreateMap<CreateCourseDTO, ExaminationSystem.Models.Course>();
            CreateMap<UpdateCourseRequestDTO, ExaminationSystem.Models.Course>();
            CreateMap<UpdateCourseRequestViewModel, UpdateCourseRequestDTO>();
            CreateMap<CourseCreateViewModel, CreateCourseDTO>();
            CreateMap<CourseInfoDTO,GetAllCoursesViewModel>();
        }
    }
}
