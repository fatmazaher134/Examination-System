namespace ExaminationSystem.ViewModels.Exam
{
    public class GetAllExamsViewModel
    {
        public string Title { get; set; }
        public ExamType Type { get; set; }
        public int NumberOfQuestions { get; set; }
        public string CourseName { get; set; }
    }
}
