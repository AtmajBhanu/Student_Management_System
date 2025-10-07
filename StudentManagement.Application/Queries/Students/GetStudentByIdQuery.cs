using MediatR;
using StudentManagement.Application.DTOs.StudentDto;

namespace StudentManagement.Application.Queries.Students
{
    public class GetStudentByIdQuery : IRequest<StudentDetailsDto?>
    {
        public int Id { get; }
        public GetStudentByIdQuery(int id) => Id = id;
    }
}
