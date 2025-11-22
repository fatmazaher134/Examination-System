namespace ExaminationSystem.ViewModels.Exam
{
    public class GetExamInfoViewModel
    {
        public string Title { get; set; }
        public ExamType Type { get; set; }
        public int NumberOfQuestions { get; set; }
        public string CourseName { get; set; }
    }
}
