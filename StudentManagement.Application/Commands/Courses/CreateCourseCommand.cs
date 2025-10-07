using MediatR;
using StudentManagement.Application.DTOs.CourseDtos;
using StudentManagement.Domain.Enums;

public class CreateCourseCommand : IRequest<CourseDetailsDto>
{
    public CreateCourseDto Dto { get; }

    public CreateCourseCommand(CreateCourseDto dto)
    {
        Dto = dto;
    }
}