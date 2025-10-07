using MediatR;
using StudentManagement.Application.DTOs.StudentDto;
using StudentManagement.Application.Interfaces;

namespace StudentManagement.Application.Commands.Students
{
    public class CreateStudentHandler : IRequestHandler<CreateStudentCommand, StudentDetailsDto>
    {
        private readonly IStudentRepositories _repo;

        public CreateStudentHandler(IStudentRepositories repo) => _repo = repo;

        public async Task<StudentDetailsDto> Handle(CreateStudentCommand request, CancellationToken cancellationToken) 
            => await _repo.CreateStudentAsync(request.Dto);

    }
}
