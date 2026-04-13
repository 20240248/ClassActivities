namespace ClassAct1.DTOs.Student
{
    public class CreateStudentDto
    {
        public required string FirstName { get; set; }

        public required string LastName { get; set; }

        public required int Age { get; set; }

        public required string Course { get; set; }
    }
}
