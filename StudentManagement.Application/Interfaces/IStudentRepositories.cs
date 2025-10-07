using StudentManagement.Application.DTOs.StudentDto;

namespace StudentManagement.Application.Interfaces
{
    public interface IStudentRepositories
    {
        Task<StudentDetailsDto> CreateStudentAsync(CreateStudentDto dto);
        Task<StudentDetailsDto> UpdateStudentAsync(UpdateStudentDto dto);
        Task DeleteStudentAsync(int id);
        Task<List<StudentListDto>> GetAllStudentsAsync();
        Task<StudentDetailsDto?> GetStudentByIdAsync(int id);
    }
}
