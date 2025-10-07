using StudentManagement.Application.DTOs.CourseDtos;
using StudentManagement.Domain.Enums;

namespace StudentManagement.Application.DTOs.StudentDto
{
    public class StudentDetailsDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Age { get; set; }
        public string Email { get; set; } = string.Empty;
        public StudentStatus status { get; set; }
        public List<CourseDto> EnrolledCourses { get; set; } = new();
    }
}
