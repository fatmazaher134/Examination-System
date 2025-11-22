

using ExaminationSystem.DTO;
using ExaminationSystem.DTO.CourseDTO;

namespace ExaminationSystem.Services
{
    public class CourseService :ICourseService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public CourseService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<GetAllCoursesDTO>> GetAllCoursesAsync()
        {
            var courses= await _unitOfWork._courseRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<GetAllCoursesDTO>>(courses);
        }

        public async Task<CourseInfoDTO> GetCourseByIdAsync(int id)
        {
            Course course = await _unitOfWork._courseRepository.GetByIdAsync(id);
            return _mapper.Map<CourseInfoDTO>(course);
        }

        public async Task AddCourse(CreateCourseDTO Entity)
        {
            await _unitOfWork._courseRepository.AddAsync(_mapper.Map<Course>(Entity));
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<bool> DeleteCourse(int id) { 
            var course = await _unitOfWork._courseRepository.GetByIdWithTrachingAsync(id);
            if (course == null)
            {
                return false;
            }
            await _unitOfWork._courseRepository.DeleteAsync(course);
            await _unitOfWork.SaveChangesAsync();
            return true;

        }

        public async Task<bool> UpdateCourse(int id, UpdateCourseRequestDTO Entity)
        {
            var course = await _unitOfWork._courseRepository.GetByIdWithTrachingAsync(id);
            if (course != null)
            {
                _mapper.Map(Entity, course);
                await _unitOfWork._courseRepository.UpdateAsync(course);
                await _unitOfWork.SaveChangesAsync();
                return true;
            }
            else
            {
                return false;
            }
        }

    }
}
