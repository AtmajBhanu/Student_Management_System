using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StudentManagement.Application.Commands.Courses;
using StudentManagement.Application.DTOs.CourseDtos;
using StudentManagement.Application.Queries.Courses;

namespace StudentManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CourseController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CourseController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpGet]
        [Authorize(Roles = "Admin,User")]
        public async Task<ActionResult<List<CourseListDto>>> GetAll()
        {
            var result = await _mediator.Send(new GetCoursesQuery());
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        [Authorize(Roles = "Admin,User")]
        public async Task<ActionResult<CourseDetailsDto>> GetById(int id)
        {
            var result = await _mediator.Send(new GetCourseByIdQuery(id));
            if (result == null) return NotFound($"Course with Id: {id} Not Found");
            return Ok(result);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<CourseDetailsDto>> Create([FromBody] CreateCourseDto dto)
        {
            var result = await _mediator.Send(new CreateCourseCommand(dto));
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }


        [HttpPut("{id:int}")]
        [Authorize (Roles = "Admin")]
        public async Task<ActionResult<CourseDetailsDto>> Update(int id,[FromBody] UpdateCourseDto dto)
        {
            if (id != dto.Id) return BadRequest("Id mismatch");
            var result = await _mediator.Send(new  UpdateCourseCommand(dto));
            return Ok(result);
        }

        [HttpDelete("{id:int}")]
        [Authorize (Roles = "Admin")]
        public async Task<ActionResult> Delete(int id)
        {
            await _mediator.Send(new  DeleteCourseCommand(id));
            return NoContent();
        }
    }
}
