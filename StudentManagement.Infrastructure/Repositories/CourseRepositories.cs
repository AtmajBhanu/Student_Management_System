using Microsoft.EntityFrameworkCore;
using StudentManagement.Application.DTOs.CourseDtos;
using StudentManagement.Application.DTOs.StudentDto;
using StudentManagement.Application.Interfaces;
using StudentManagement.Domain.Entities;
using StudentManagement.Infrastructure.Data;

namespace StudentManagement.Infrastructure.Repositories
{
    public class CourseRepositories : ICourseRepositories
    {
        private readonly AppDbContext _db;

        public CourseRepositories(AppDbContext db) =>_db = db;
        public async Task<CourseDetailsDto> CreateCourseAsync(CreateCourseDto dto)
        {
            var course = new Course
            {
                Title = dto.Title,
                Credits = dto.Credits,
                Level = dto.Level,
            };

            _db.Courses.Add(course);
            await _db.SaveChangesAsync();

            return new CourseDetailsDto
            {
                Id = course.Id,
                Title = course.Title,
                Credits = course.Credits,
                Level = course.Level,
                EnrolledStudents = new List<StudentListDto>()
            };
        }

        public async Task<CourseDetailsDto> UpdateCourseAsync(UpdateCourseDto dto)
        {
            var course = await _db.Courses
                .Include(e => e.Enrollments).ThenInclude(s => s.Student)
                .FirstOrDefaultAsync(c => c.Id == dto.Id);
            if (course == null) throw new KeyNotFoundException("Course not Found");
            course.Title = dto.Title;
            course.Credits = dto.Credits;
            course.Level = dto.Level;
            await _db.SaveChangesAsync();

            return new CourseDetailsDto
            {
                Id = course.Id,
                Title = course.Title,
                Credits = course.Credits,
                Level = course.Level,
                EnrolledStudents = course.Enrollments.Select(e => new StudentListDto
                {
                    Id = e.StudentId,
                    Name = e.Student.Name,
                    status = e.Student.Status
                }).ToList(),
            };
        }
        public async Task DeleteCourseAsync(int id)
        {
            var Course = await _db.Courses.FindAsync(id);
            if (Course != null)
            {
                _db.Courses.Remove(Course);
                await _db.SaveChangesAsync();
            }
        }

        public async Task<List<CourseListDto>> GetAllCourseAsync()
        {
            return await _db.Courses
                .Select(c => new CourseListDto
                {
                    Id = c.Id,
                    Title = c.Title,
                }).ToListAsync();
        }

        public async Task<CourseDetailsDto?> GetCourseByIdAsync(int id)
        {
            var course = await _db.Courses
                .Include(e => e.Enrollments)
                .ThenInclude(s => s.Student)
                .FirstOrDefaultAsync(c => c.Id == id);
            if (course == null) return null;

            return new CourseDetailsDto
            {
                Id = course.Id,
                Title = course.Title,
                Credits = course.Credits,
                Level = course.Level,
                EnrolledStudents = course.Enrollments
                .Select(e => new StudentListDto
                {
                    Id = e.Student.Id,
                    Name = e.Student.Name,
                    status = e.Student.Status,
                }).ToList(),
            };
        }


    }
}
