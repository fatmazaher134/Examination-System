using ExaminationSystem.ViewModels.Exam;

namespace ExaminationSystem.DTO.ExamDTO
{
    public class ExamProfile : Profile
    {
        public ExamProfile() {
            CreateMap<Exam, GetAllExamsDTO>();
            CreateMap<Exam, GetExamInfoDTO>();
            CreateMap<CreateExamDTO, Exam>();
            CreateMap<UpdateExamDTO, Exam>();
            CreateMap<GetAllExamsDTO, GetAllExamsViewModel>().ReverseMap();
            CreateMap<GetExamInfoDTO, GetExamInfoViewModel>().ReverseMap();
            CreateMap<CreateExamViewModel, CreateExamDTO>();
            CreateMap<UpdateExamViewModel, UpdateExamDTO>(); 

        }
    }
}
