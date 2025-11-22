

namespace ExaminationSystem.Repositories
{
    public class CourseRepository : GenericRepository<Course>, ICourseRepository
    {
        public CourseRepository(QuizContext context) : base(context)
        {
        }
    }
}
