using MediatR;
using StudentManagement.Application.DTOs.CourseDtos;

namespace StudentManagement.Application.Queries.Courses
{
    public class GetCoursesQuery : IRequest<List<CourseListDto>> { }
}
