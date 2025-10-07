using MediatR;
using StudentManagement.Application.DTOs.CourseDtos;
using StudentManagement.Application.Interfaces;

namespace StudentManagement.Application.Commands.Courses
{
    public class CreateCourseHandler : IRequestHandler<CreateCourseCommand, CourseDetailsDto>
    {
        private readonly ICourseRepositories _repo;

        public CreateCourseHandler(ICourseRepositories repo) => _repo = repo;

        public async Task<CourseDetailsDto> Handle(CreateCourseCommand request, CancellationToken cancellationToken)
            => await _repo.CreateCourseAsync(request.Dto);
    }
}
