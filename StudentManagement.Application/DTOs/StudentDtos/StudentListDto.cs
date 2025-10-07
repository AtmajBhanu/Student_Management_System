using StudentManagement.Domain.Enums;

namespace StudentManagement.Application.DTOs.StudentDto
{
    public class StudentListDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public StudentStatus status { get; set; }
    }
}
