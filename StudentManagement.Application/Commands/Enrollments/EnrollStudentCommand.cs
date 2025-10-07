using MediatR;
using StudentManagement.Application.DTOs.Enrollment;

namespace StudentManagement.Application.Commands.Enrollments
{
    public class EnrollStudentCommand : IRequest<EnrollmentDto?>
    {
        public int StudentId { get; }
        public int CourseId { get; }
        public EnrollStudentCommand(int studentId, int courseId)
        {
            StudentId = studentId;
            CourseId = courseId;
        }
    }
}
