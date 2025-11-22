namespace ExaminationSystem.DTO.ExamDTO
{
    public class GetExamInfoDTO
    {
        public string Title { get; set; }
        public ExamType Type { get; set; }
        public int NumberOfQuestions { get; set; }
        public string CourseName { get; set; }
    }
}
