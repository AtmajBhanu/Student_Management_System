using MediatR;
using StudentManagement.Application.DTOs.CourseDtos;
using StudentManagement.Application.Interfaces;
using StudentManagement.Application.Queries.Courses;


namespace StudentManagement.Application.Queries.Students
{
    public class GetCourseByIdHandler : IRequestHandler<GetCourseByIdQuery, CourseDetailsDto?>
    {
        private readonly ICourseRepositories _repo;

        public GetCourseByIdHandler(ICourseRepositories repo) => _repo = repo;

        public async Task<CourseDetailsDto?> Handle(GetCourseByIdQuery request, CancellationToken cancellationToken)
            => await _repo.GetCourseByIdAsync(request.Id);

    }
}
