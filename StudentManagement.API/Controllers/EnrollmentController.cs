using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StudentManagement.Application.Commands.Enrollments;
using StudentManagement.Application.DTOs.Enrollment;
using StudentManagement.Application.Queries.Enrollment;

namespace StudentManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EnrollmentController : ControllerBase
    {
        private readonly IMediator _mediator;

        public EnrollmentController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<ActionResult<List<EnrollmentListDto>>> GetAll()
        {
            var result = await _mediator.Send(new GetEnrollmentQuery());
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<EnrollmentDto>> Enroll([FromQuery] int studentId, [FromQuery] int courseId)
        {
            var result = await _mediator.Send(new EnrollStudentCommand(studentId, courseId));
            if (result == null) return BadRequest("Could not enroll student");
            return Ok(result);
        }
    }
}
