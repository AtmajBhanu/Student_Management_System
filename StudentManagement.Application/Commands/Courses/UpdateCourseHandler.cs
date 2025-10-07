using MediatR;
using StudentManagement.Application.DTOs.CourseDtos;
using StudentManagement.Application.Interfaces;

namespace StudentManagement.Application.Commands.Courses
{
    public class UpdateCourseHandler : IRequestHandler<UpdateCourseCommand, CourseDetailsDto>
    {
        private readonly ICourseRepositories _repo;

        public UpdateCourseHandler(ICourseRepositories repo) => _repo = repo;

        public async Task<CourseDetailsDto> Handle(UpdateCourseCommand request, CancellationToken cancellationToken)
            => await _repo.UpdateCourseAsync(request.Dto);
    }
}
