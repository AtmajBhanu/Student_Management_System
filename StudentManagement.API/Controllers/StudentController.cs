using MediatR;
using Microsoft.AspNetCore.Mvc;
using StudentManagement.Application.Commands.Students;
using StudentManagement.Application.DTOs.StudentDto;
using StudentManagement.Application.Queries.Students;

namespace StudentManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly IMediator _mediator;

        public StudentController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<ActionResult<List<StudentListDto>>> GetAll()
        {
            var result = await _mediator.Send(new GetStudentsQuery());
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<StudentDetailsDto>> GetById(int id)
        {
            var result = await _mediator.Send(new GetStudentByIdQuery(id));
            if (result == null) return NotFound($"Student with Id {id} not Found");
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<StudentDetailsDto>> Create([FromBody] CreateStudentDto Dto)
        {
            var result = await _mediator.Send(new CreateStudentCommand(Dto));
            return CreatedAtAction(nameof(GetById),new { id = result.Id }, result);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<StudentDetailsDto>> Update(int id, [FromBody] UpdateStudentDto Dto)
        {
            if (id != Dto.Id) return BadRequest("Id Mismatch");

            var result = await _mediator.Send(new UpdateStudentCommand(Dto));
            return Ok(result);
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult> Delete(int id)
        {
            await _mediator.Send(new DeleteStudentCommand(id));
            return NoContent();
        }
    }
}
