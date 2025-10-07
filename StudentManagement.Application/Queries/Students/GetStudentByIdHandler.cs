using MediatR;
using StudentManagement.Application.DTOs.StudentDto;
using StudentManagement.Application.Interfaces;

namespace StudentManagement.Application.Queries.Students
{
    public class GetStudentByIdHandler : IRequestHandler<GetStudentByIdQuery, StudentDetailsDto?>
    {
        private readonly IStudentRepositories _repo;

        public GetStudentByIdHandler(IStudentRepositories repo) => _repo = repo;

        public async Task<StudentDetailsDto?> Handle(GetStudentByIdQuery request, CancellationToken cancellationToken)
            => await _repo.GetStudentByIdAsync(request.Id);

    }
}
