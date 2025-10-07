using MediatR;
using StudentManagement.Application.DTOs.StudentDto;

namespace StudentManagement.Application.Commands.Students
{
    public class DeleteStudentCommand : IRequest<Unit>
    {
        public int Id { get; }

        public DeleteStudentCommand(int id) => Id = id;
    }
}
