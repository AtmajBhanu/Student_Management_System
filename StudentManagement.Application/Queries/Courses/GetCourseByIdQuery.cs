using MediatR;
using StudentManagement.Application.DTOs.CourseDtos;

namespace StudentManagement.Application.Queries.Courses
{
    public class GetCourseByIdQuery : IRequest<CourseDetailsDto?>
    {
        public int Id { get; }
        public GetCourseByIdQuery(int id) => Id = id;
    }
}
