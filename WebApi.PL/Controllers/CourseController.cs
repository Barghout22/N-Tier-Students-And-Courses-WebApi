using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Webapi.DAL.Entities;
using WebApi.BLL.Service.Abstraction;
using WebApi.BLL.Service.Implementation;

namespace WebApi.PL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CourseController : ControllerBase
    {
        public readonly ICourseService courseService;
        public CourseController(ICourseService courseService)
        {
            this.courseService = courseService;
        }

        [HttpGet("Courses")]
        public IActionResult GetAll()
        {
            var courses = courseService.GetActiveCourse();
            if (courses.Result == null)
                return NotFound(courses.ErrorMessage); // 404

            return Ok(courses.Result);
        }

        [HttpGet("Courses/{Id}")]
        public IActionResult GetById([FromRoute] int Id)
        {
            var course = courseService.GetById(Id);
            if (course.Result == null)
                return NotFound(course.ErrorMessage);
            return Ok(course.Result);
        }

        [HttpPost("Courses")]
        public IActionResult Create(Course c)
        {
            courseService.Create(c);
            return Created();
        }

        [HttpPut("Courses/{Id}")]
        public IActionResult Update( Course c)
        {
            courseService.Update(c);
            return Ok();
        }

        [HttpDelete("Courses/{Id}")]
        public IActionResult Delete([FromRoute] int Id)
        {
            var courseToBeDeleted = courseService.GetById(Id);
            if (courseToBeDeleted.Result == null)
                return NotFound(courseToBeDeleted.ErrorMessage);
            courseService.Delete(courseToBeDeleted.Result);
            return Ok();
        }
    }
}
