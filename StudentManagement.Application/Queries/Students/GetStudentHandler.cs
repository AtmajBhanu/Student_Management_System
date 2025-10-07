using MediatR;
using StudentManagement.Application.DTOs.StudentDto;
using StudentManagement.Application.Interfaces;

namespace StudentManagement.Application.Queries.Students
{
    public class GetStudentHandler : IRequestHandler<GetStudentsQuery, List<StudentListDto>>
    {
        private readonly IStudentRepositories _repo;

        public GetStudentHandler(IStudentRepositories repo) => _repo = repo;

        public async Task<List<StudentListDto>> Handle(GetStudentsQuery request, CancellationToken cancellationToken)
            => await _repo.GetAllStudentsAsync();

    }
}
