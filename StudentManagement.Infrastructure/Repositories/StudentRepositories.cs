using Microsoft.EntityFrameworkCore;
using StudentManagement.Application.DTOs.CourseDtos;
using StudentManagement.Application.DTOs.Enrollment;
using StudentManagement.Application.DTOs.StudentDto;
using StudentManagement.Application.Interfaces;
using StudentManagement.Domain.Entities;
using StudentManagement.Infrastructure.Data;

namespace StudentManagement.Infrastructure.Repositories
{
    public class StudentRepositories : IStudentRepositories
    {
        private readonly AppDbContext _db;

        public StudentRepositories(AppDbContext db) => _db = db;

        public async Task<StudentDetailsDto> CreateStudentAsync(CreateStudentDto dto)
        {
            var student = new Student {Name = dto.Name, Age = dto.Age, Email = dto.Email,Status = dto.Status};
            _db.Students.Add(student);
            await _db.SaveChangesAsync();

            return new StudentDetailsDto
            {
                Id = student.Id,
                Name = student.Name,
                Age = student.Age,
                Email = student.Email,
                status = student.Status,
                EnrolledCourses = new List<CourseDto>()
            };
        }

        public async Task<StudentDetailsDto> UpdateStudentAsync(UpdateStudentDto dto)
        {
            var student = await _db.Students
                .Include(e => e.Enrollments).ThenInclude(c => c.Course)
                .FirstOrDefaultAsync(e => e.Id == dto.Id);
            if (student == null) throw new KeyNotFoundException("Student not found");

            student.Name = dto.Name;
            student.Age = dto.Age;
            student.Email = dto.Email;
            student.Status = dto.Status;
            await _db.SaveChangesAsync();

            return new StudentDetailsDto
            {
                Id = student.Id,
                Name = student.Name,
                Age = student.Age,
                Email = student.Email,
                status = student.Status,
                EnrolledCourses = student.Enrollments.Select(e => new CourseDto
                {
                    Id = e.CourseId,
                    Title = e.Course.Title,
                    Credits = e.Course.Credits
                }).ToList(),
            };
        }

        public async Task DeleteStudentAsync(int id)
        {
            var student = await _db.Students.FindAsync(id);
            if(student != null)
            {
                _db.Students.Remove(student);
                await _db.SaveChangesAsync();
            }
        }


        public async Task<List<StudentListDto>> GetAllStudentsAsync()
        {
            return await _db.Students
                .Select(s => new StudentListDto
                {
                    Id = s.Id,
                    Name = s.Name,
                    status = s.Status,
                }).ToListAsync();
        }

        public async Task<StudentDetailsDto?> GetStudentByIdAsync(int id)
        {
            var student = await _db.Students
                .Include(s => s.Enrollments)
                .ThenInclude(e => e.Course)
                .FirstOrDefaultAsync(s => s.Id == id);
            if (student == null) return null;

            return new StudentDetailsDto
            {
                Id = student.Id,
                Name = student.Name,
                Age = student.Age,
                Email = student.Email,
                status = student.Status,
                EnrolledCourses = student.Enrollments
                .Select(e => new CourseDto
                {
                    Id = e.Course.Id,
                    Title = e.Course.Title,
                    Credits = e.Course.Credits,
                    Level = e.Course.Level
                }).ToList()
            };
        }
    }
}
