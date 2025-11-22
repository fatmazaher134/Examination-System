namespace ExaminationSystem.DTO.InstructorDTO
{
    public class CreateInstructorDTO
    {
        public string FullName { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public Role Role { get; } = Role.Instructor;
    }
}
