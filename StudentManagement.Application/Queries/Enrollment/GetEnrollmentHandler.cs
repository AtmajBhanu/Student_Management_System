using MediatR;
using StudentManagement.Application.DTOs.Enrollment;
using StudentManagement.Application.Interfaces;

namespace StudentManagement.Application.Queries.Enrollment
{
    internal class GetEnrollmentHandler : IRequestHandler<GetEnrollmentQuery,List<EnrollmentListDto>>
    {
        private readonly IEnrollmentRepositories _repo;

        public GetEnrollmentHandler(IEnrollmentRepositories repo) => _repo = repo;

        public async Task<List<EnrollmentListDto>> Handle(GetEnrollmentQuery request, CancellationToken cancellationToken)
            => await _repo.GetAllEnrollStudentsAsync();
    }
}
