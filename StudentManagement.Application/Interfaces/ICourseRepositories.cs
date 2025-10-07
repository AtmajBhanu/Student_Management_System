using StudentManagement.Application.DTOs.CourseDtos;

namespace StudentManagement.Application.Interfaces
{
    public interface ICourseRepositories
    {
        Task<CourseDetailsDto> CreateCourseAsync(CreateCourseDto dto);
        Task<CourseDetailsDto> UpdateCourseAsync(UpdateCourseDto dto);
        Task DeleteCourseAsync(int id);
        Task<List<CourseListDto>> GetAllCourseAsync();
        Task<CourseDetailsDto?> GetCourseByIdAsync(int id);
    }
}
