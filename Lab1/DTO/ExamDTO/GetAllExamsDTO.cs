namespace ExaminationSystem.DTO.ExamDTO
{
    public class GetAllExamsDTO
    {
        public string Title { get; set; }
        public ExamType Type { get; set; }
        public int NumberOfQuestions { get; set; }
        public string CourseName { get; set; }

    }
}
