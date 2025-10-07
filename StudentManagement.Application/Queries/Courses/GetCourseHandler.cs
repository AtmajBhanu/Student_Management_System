using MediatR;
using StudentManagement.Application.DTOs.CourseDtos;
using StudentManagement.Application.Interfaces;

namespace StudentManagement.Application.Queries.Courses
{
    public class GetCourseHandler : IRequestHandler<GetCoursesQuery, List<CourseListDto>>
    {
        private readonly ICourseRepositories _repo;

        public GetCourseHandler(ICourseRepositories repo) => _repo = repo;

        public async Task<List<CourseListDto>> Handle(GetCoursesQuery request, CancellationToken cancellationToken)
            => await _repo.GetAllCourseAsync();
    }
}
