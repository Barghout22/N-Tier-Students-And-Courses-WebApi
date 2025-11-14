using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using Webapi.DAL.Entities;
using WebApi.BLL.Service.Abstraction;

namespace WebApi.PL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class StudentController : ControllerBase
    {
        public readonly IStudentService studentService;
        
        public StudentController(IStudentService studentService)
        {
            this.studentService = studentService;
           
        }
        [HttpGet("Students")]
        public IActionResult GetAll() {
            var students = studentService.GetActiveStudent();
            if (students.Result == null)
                return NotFound(students.ErrorMessage); // 404

            return Ok(students.Result);
        }
        
        [HttpGet("Students/{Id}")]
        public IActionResult GetById([FromRoute] int Id) {
            var student = studentService.GetById(Id);
            if (student.Result == null)
                return NotFound(student.ErrorMessage);
            return Ok(student.Result);
        }
        
        [HttpPost("Students")]
        public IActionResult Create(Student s) {
            studentService.Create(s);
            return Created();
        }
        
        [HttpPut("Students/{Id}")]
        public IActionResult Update( [FromBody]Student s) {
            studentService.Update(s);
            return Ok();
        }

        [HttpDelete("Students/{Id}")]
        public IActionResult Delete([FromRoute] int Id)
        {
            var studentToBeDeleted = studentService.GetById(Id);
            if (studentToBeDeleted.Result == null)
                return NotFound(studentToBeDeleted.ErrorMessage);
            studentService.Delete(studentToBeDeleted.Result);
            return Ok();
        }
    }
}
