

using MediatR;
using StudentManagement.Application.DTOs.CourseDtos;

namespace StudentManagement.Application.Commands.Courses
{
    public class DeleteCourseCommand : IRequest<Unit>
    {
        public int Id { get; }

        public DeleteCourseCommand(int id) => Id = id;
    }
}
