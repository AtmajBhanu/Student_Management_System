using MediatR;
using StudentManagement.Application.DTOs.Enrollment;

namespace StudentManagement.Application.Queries.Enrollment
{
    public class GetEnrollmentQuery : IRequest<List<EnrollmentListDto>> { }
    
}
