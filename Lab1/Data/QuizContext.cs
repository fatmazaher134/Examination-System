

namespace ExaminationSystem.Data
{
    public class QuizContext : DbContext
    {
        public DbSet<Instructor> Instructors { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Exam> Exams { get; set; }
        public DbSet<StudentCourse> StudentCourses { get; set; }
        public DbSet<Question> Questions { get; set; }
        public DbSet<Choice> Choice { get; set; }
        public DbSet<ExamQuestion> ExamQuestions { get; set; }
        public DbSet<StudentExam> StudentExams { get; set; }
        public DbSet<StudentAnswer> StudentAnswers { get; set; }
        public DbSet<PreRequesit> PreRequesits { get; set; }

        public DbSet<RoleFeature> RoleFeatures { get; set; }
        public DbSet<User> Users { get; set; }
        public QuizContext(DbContextOptions<QuizContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().ToTable("Users");
            modelBuilder.Entity<Student>().ToTable("Students");
            modelBuilder.Entity<Instructor>().ToTable("Instructors");


            var adminId = 1;

            modelBuilder.Entity<User>().HasData(new User
            {
                ID = adminId,
                FullName = "System Administrator",
                UserName = "admin",
                Email = "admin@system.com",
                
                PasswordHash = "1234",
                Role = Models.Enums.Role.Admin, 
                IsDeleted = false,
                CreatedDate = DateTime.Now, 
                UpdatedDate = DateTime.Now,
                CreatedBy = 0,
                UpdatedBy = 0
            });
            
            var allFeatures = Enum.GetValues(typeof(Models.Enums.Feature))
                                  .Cast<Models.Enums.Feature>();

            var roleFeaturesList = new List<RoleFeature>();
            int idCounter = 1;

            foreach (var feature in allFeatures)
            {
                roleFeaturesList.Add(new RoleFeature
                {
                    ID = idCounter++, 
                    Role = Models.Enums.Role.Admin,
                    Feature = feature,
                    IsDeleted = false,
                    CreatedDate = DateTime.Now,
                    UpdatedDate = DateTime.Now,
                    CreatedBy = adminId,
                    UpdatedBy = adminId
                });
            }

            modelBuilder.Entity<RoleFeature>().HasData(roleFeaturesList);
        }
    }

    }

