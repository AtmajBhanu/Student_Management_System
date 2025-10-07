using MediatR;
using StudentManagement.Application.DTOs.StudentDto;
using StudentManagement.Application.Interfaces;

namespace StudentManagement.Application.Commands.Students
{
    public class UpdateStudentCommand : IRequest<StudentDetailsDto>
    {
        public UpdateStudentDto Dto { get; }
        public UpdateStudentCommand(UpdateStudentDto dto) => Dto = dto;
    }
}
