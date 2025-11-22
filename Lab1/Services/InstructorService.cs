namespace ExaminationSystem.Services
{
    public class InstructorService : IInstructorService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public InstructorService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<GetAllInstructorsDTO>> GetAllInstructors()
        {
            var instructors = await _unitOfWork._instructorRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<GetAllInstructorsDTO>>(instructors);
        }

        public async Task<GetInstructorInfoDTO> GetInstructorById(int id)
        {
            var instructor = await _unitOfWork._instructorRepository.GetByIdAsync(id);
            return _mapper.Map<GetInstructorInfoDTO>(instructor);
        }
        public async Task<bool> AddInstructor(CreateInstructorDTO instructorDTO)
        {
            var instructor = _mapper.Map<Instructor>(instructorDTO);
            await _unitOfWork._instructorRepository.AddAsync(instructor);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }
        public async Task<bool> UpdateInstructor(int id, UpdateInstructorDTO instructorDTO)
        {
            var existingInstructor = await _unitOfWork._instructorRepository.GetByIdWithTrachingAsync(id);
            if (existingInstructor == null)
            {
                return false;
            }
            _mapper.Map(instructorDTO, existingInstructor);
            await _unitOfWork._instructorRepository.UpdateAsync(existingInstructor);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }
        public async Task<bool> DeleteInstructor(int id)
        {
            var existingInstructor = await _unitOfWork._instructorRepository.GetByIdWithTrachingAsync(id);
            if (existingInstructor == null)
            {
                return false;
            }
            await _unitOfWork._instructorRepository.DeleteAsync(existingInstructor);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

    }
}
