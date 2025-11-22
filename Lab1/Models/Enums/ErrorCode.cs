namespace ExaminationSystem.Models.Enums
{
    public enum ErrorCode
    {
        NoError = 0,

        InvalidCouseID = 100,
        CourseNotFound = 101,


        InstructorNotFound = 201,
        InvalidLogin = 202,
    }
}
