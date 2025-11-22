
namespace ExaminationSystem.Services
{
    public class ExamService : IExamService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public ExamService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<GetAllExamsDTO>> GetAllExamsAsync()
        {
            var exams = await _unitOfWork._examRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<GetAllExamsDTO>>(exams);
        }

        public async Task<GetExamInfoDTO> GetExamByIdAsync(int examId)
        {
            var exam = await _unitOfWork._examRepository.GetByIdAsync(examId);
            return _mapper.Map<GetExamInfoDTO>(exam);
        }

        public async Task<bool> CreateExamAsync(CreateExamDTO createExamDTO)
        {
            var exam = _mapper.Map<Exam>(createExamDTO);
            await _unitOfWork._examRepository.AddAsync(exam);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateExamAsync(int examId, UpdateExamDTO updateExamDTO)
        {
            Exam exam = await _unitOfWork._examRepository.GetByIdWithTrachingAsync(examId);
            if (exam == null) return false;
            _mapper.Map(updateExamDTO, exam);
            await _unitOfWork._examRepository.UpdateAsync(exam);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteExamAsync(int examId)
        {
            Exam exam = await _unitOfWork._examRepository.GetByIdWithTrachingAsync(examId);
            if (exam == null) return false;
            await _unitOfWork._examRepository.DeleteAsync(exam);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }
    }
}