namespace ExaminationSystem.Interfaces.Services
{
    public interface IInstructorService
    {
        Task<GetInstructorInfoDTO> GetInstructorById(int id);
        Task<IEnumerable<GetAllInstructorsDTO>> GetAllInstructors();
        Task<bool> AddInstructor(CreateInstructorDTO instructor);
        Task<bool> UpdateInstructor(int id, UpdateInstructorDTO instructor);
        Task<bool> DeleteInstructor(int id);


    }
}
