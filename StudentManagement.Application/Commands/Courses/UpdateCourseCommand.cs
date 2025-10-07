using MediatR;
using StudentManagement.Application.DTOs.CourseDtos;

namespace StudentManagement.Application.Commands.Courses
{
    public class UpdateCourseCommand : IRequest<CourseDetailsDto>
    {
        public UpdateCourseDto Dto { get; }
        public UpdateCourseCommand(UpdateCourseDto dto) => Dto = dto;
    }
}
