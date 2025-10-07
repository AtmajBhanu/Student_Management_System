using StudentManagement.Application.DTOs.Enrollment;

namespace StudentManagement.Application.Interfaces
{
    public interface IEnrollmentRepositories
    {
        Task<EnrollmentDto> EnrollStudentAsync(int StudentId, int CourseId);
        Task<List<EnrollmentListDto>> GetAllEnrollStudentsAsync();
    }
}
