

namespace ExaminationSystem.Repository
{
    public class UnitOfWork: IUnitOfWork ,IDisposable
    {
        private readonly QuizContext _context;
        public ICourseRepository _courseRepository { get; private set; }
        public IInstructorRepository _instructorRepository { get; private set; }
        public IExamRepository _examRepository { get; private set; }

        public UnitOfWork(QuizContext context)
        {
            _context = context;
            _courseRepository = new CourseRepository(_context);
            _instructorRepository = new InstructorRepository(_context);
            _examRepository = new ExamRepository(_context);
        }

        public void Dispose()
        {
            _context.Dispose();
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
