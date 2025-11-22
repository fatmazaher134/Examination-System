namespace ExaminationSystem.DTO.CourseDTO
{
    public class CourseInfoDTO
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int Hours { get; set; }
        public GetInstructorInfoDTO Instructor { get; set; }
    }
}
