
using MediatR;
using StudentManagement.Application.Interfaces;

namespace StudentManagement.Application.Commands.Courses
{
    public class DeleteCourseHandler : IRequestHandler<DeleteCourseCommand, Unit>
    {
        private readonly ICourseRepositories _repo;

        public DeleteCourseHandler(ICourseRepositories repo) => _repo = repo;

        public async Task<Unit> Handle(DeleteCourseCommand request, CancellationToken cancellationToken)
        {
            await _repo.DeleteCourseAsync(request.Id);
            return Unit.Value;
        }
    }
}
