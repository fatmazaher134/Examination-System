
namespace ExaminationSystem.Repositories
{
    public class InstructorRepository : GenericRepository<Instructor>, IInstructorRepository
    {
        public InstructorRepository(QuizContext context) : base(context)
        {
        }
    }
}
