using MediatR;
using StudentManagement.Application.DTOs.StudentDto;
using StudentManagement.Application.Interfaces;

namespace StudentManagement.Application.Commands.Students
{
    public class UpdateStudentHandler : IRequestHandler<UpdateStudentCommand, StudentDetailsDto>
    {
        private readonly IStudentRepositories _repo;

        public UpdateStudentHandler(IStudentRepositories repo) => _repo = repo;

        public async Task<StudentDetailsDto> Handle(UpdateStudentCommand request, CancellationToken cancellationToken)
            => await _repo.UpdateStudentAsync(request.Dto);
    }
}
