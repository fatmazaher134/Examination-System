namespace ExaminationSystem.Interfaces.Repository
{
    public interface IUnitOfWork
    {
        ICourseRepository _courseRepository { get; }
        IInstructorRepository _instructorRepository { get; }
        IExamRepository _examRepository { get; }
        Task SaveChangesAsync();
    }
}
