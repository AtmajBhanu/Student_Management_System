using MediatR;
using StudentManagement.Application.DTOs.Enrollment;
using StudentManagement.Application.Interfaces;

namespace StudentManagement.Application.Commands.Enrollments
{
    public class EnrollStudentHandler : IRequestHandler<EnrollStudentCommand, EnrollmentDto?>
    {
        private readonly IEnrollmentRepositories _repo;
        public EnrollStudentHandler(IEnrollmentRepositories repo) => _repo = repo;

        public async Task<EnrollmentDto?> Handle(EnrollStudentCommand request, CancellationToken cancellationToken)
            => await _repo.EnrollStudentAsync(request.StudentId, request.CourseId);
    }
}
