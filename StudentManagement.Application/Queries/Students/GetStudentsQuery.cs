using MediatR;
using StudentManagement.Application.DTOs.StudentDto;

namespace StudentManagement.Application.Queries.Students
{
    public class GetStudentsQuery : IRequest<List<StudentListDto>> { }
}
