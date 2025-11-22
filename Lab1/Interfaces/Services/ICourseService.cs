
using ExaminationSystem.DTO;
using ExaminationSystem.DTO.CourseDTO;

namespace ExaminationSystem.Interfaces.Services
{
    public interface ICourseService
    {
        Task<IEnumerable<GetAllCoursesDTO>> GetAllCoursesAsync();
        Task<CourseInfoDTO> GetCourseByIdAsync(int id);
        Task AddCourse(CreateCourseDTO Entity);
        Task<bool> UpdateCourse(int id, UpdateCourseRequestDTO Entity);
        Task<bool> DeleteCourse(int id);
    }
}
