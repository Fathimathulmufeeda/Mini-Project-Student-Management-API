namespace StudentManagementAPI.DTOs
{
    public class StudentResponseDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public DateOnly DOB { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public int CourseId { get; set; }
    }
}
