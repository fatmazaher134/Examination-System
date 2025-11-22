
namespace ExaminationSystem.Repositories
{
    public class ExamRepository : GenericRepository<Exam>, IExamRepository
    {
        public ExamRepository(QuizContext context) : base(context)
        {
        }
    }
}
