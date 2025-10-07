using MediatR;
using StudentManagement.Application.DTOs.StudentDto;

namespace StudentManagement.Application.Commands.Students
{
    public class CreateStudentCommand : IRequest<StudentDetailsDto>
    {
        public CreateStudentDto Dto { get; }
        public CreateStudentCommand(CreateStudentDto dto) => Dto = dto;
    }
}
