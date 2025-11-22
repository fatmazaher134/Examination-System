
namespace ExaminationSystem.Interfaces.Services
{
    public interface IExamService
    {
        public Task<IEnumerable<GetAllExamsDTO>> GetAllExamsAsync();
        public Task<GetExamInfoDTO> GetExamByIdAsync(int examId);
        public Task<bool> CreateExamAsync(CreateExamDTO createExamDTO);
        public Task<bool> UpdateExamAsync(int examId, UpdateExamDTO updateExamDTO);
        public Task<bool> DeleteExamAsync(int examId);
    }
}
