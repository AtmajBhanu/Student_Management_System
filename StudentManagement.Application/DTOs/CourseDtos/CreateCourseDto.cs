using StudentManagement.Domain.Enums;

namespace StudentManagement.Application.DTOs.CourseDtos
{
    public class CreateCourseDto
    {
        public string Title { get; set; } = string.Empty;
        public int Credits { get; set; }
        public CourseLevel Level { get; set; }
    }
}
