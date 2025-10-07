using Microsoft.EntityFrameworkCore;
using StudentManagement.Application.DTOs.Enrollment;
using StudentManagement.Application.Interfaces;
using StudentManagement.Domain.Entities;
using StudentManagement.Infrastructure.Data;

namespace StudentManagement.Infrastructure.Repositories
{
    public class EnrollmentRepositories : IEnrollmentRepositories
    {
        private readonly AppDbContext _db;

        public EnrollmentRepositories(AppDbContext db) => _db = db;
        public async Task<EnrollmentDto> EnrollStudentAsync(int studentId, int courseId)
        {
            var student = await _db.Students.FindAsync(studentId);
            var course = await _db.Courses.FindAsync(courseId);

            if (student == null || course == null) throw new Exception("Invalid Student or course");

            var enrollment = new Enrollment
            {
                StudentId = studentId,
                CourseId = courseId,
                EnrolledOn = DateTime.UtcNow
            };
            _db.Enrollments.Add(enrollment);
            await _db.SaveChangesAsync();

            return new EnrollmentDto
            {
                StudentId = student.Id,
                StudentName = student.Name,
                CourseId = course.Id,
                CourseName = course.Title,
                EnrolledOn = DateTime.UtcNow
            };
        }

        public async Task<List<EnrollmentListDto>> GetAllEnrollStudentsAsync()
        {
            return await _db.Enrollments
                .Include(e => e.Student)
                .Include(e => e.Course)
                .Select(e => new EnrollmentListDto
                {
                    StudentId = e.StudentId,
                    StudentName = e.Student.Name,
                    CourseId = e.CourseId,
                    CourseName = e.Course.Title,
                    EnrolledOn = DateTime.UtcNow
                }).ToListAsync();
        }
    }
}
