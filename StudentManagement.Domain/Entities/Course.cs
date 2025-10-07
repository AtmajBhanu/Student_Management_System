
using StudentManagement.Domain.Enums;

namespace StudentManagement.Domain.Entities
{
    public class Course
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int Credits { get; set; }
        public CourseLevel Level { get; set; }

        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();


    }
}
