using MediatR;
using StudentManagement.Application.Interfaces;


namespace StudentManagement.Application.Commands.Students
{
    public class DeleteStudentHandler : IRequestHandler<DeleteStudentCommand, Unit>
    {
        private readonly IStudentRepositories _repo;

        public DeleteStudentHandler(IStudentRepositories repo) => _repo = repo;

        public async Task<Unit> Handle(DeleteStudentCommand request, CancellationToken cancellationToken)
        {
            await _repo.DeleteStudentAsync(request.Id);
            return Unit.Value;
        }
    }
}
