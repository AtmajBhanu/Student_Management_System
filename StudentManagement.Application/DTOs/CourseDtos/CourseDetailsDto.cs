using StudentManagement.Application.DTOs.StudentDto;
using StudentManagement.Domain.Enums;

namespace StudentManagement.Application.DTOs.CourseDtos
{
    public class CourseDetailsDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int Credits { get; set; }
        public CourseLevel Level { get; set; }

        public List<StudentListDto> EnrolledStudents { get; set; } = new(); 
    }
}
