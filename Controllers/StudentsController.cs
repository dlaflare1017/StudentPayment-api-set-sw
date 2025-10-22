using Microsoft.AspNetCore.Mvc;
using StudentPaymentApi.Services;
using StudentPaymentApi.ViewModels;
using Microsoft.EntityFrameworkCore;
using StudentPaymentApi.Models;

namespace StudentPaymentApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        private readonly StudentService _service;

        public StudentsController(StudentService service)
        {
            _service = service;
        }

        [HttpGet("overpaid")]
        public ActionResult<List<SpecialtyGroupViewModel>> GetOverpaidStudents()
        {
            var result = _service.GetOverpaidStudentsGrouped();
            return Ok(result);
        }

        [HttpGet("debtors")]
        public ActionResult<List<SpecialtyGroupViewModel>> GetDebtorsBySpecialty()
        {
            var result = _service.GetDebtorsGroupedBySpecialty();
            return Ok(result);
        }

        // GET: api/students
        [HttpGet]
        public async Task<ActionResult<IEnumerable<StudentViewModel>>> GetAll()
        {
            var students = await _service.GetAllStudentsAsync();
            return Ok(students);
        }

        // GET: api/students/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<StudentViewModel>> GetById(int id)
        {
            var student = await _service.GetStudentByIdAsync(id);
            if (student == null)
                return NotFound();
            return Ok(student);
        }

        // POST: api/students
        [HttpPost]
        public async Task<ActionResult<StudentViewModel>> Create(StudentViewModel model)
        {
            var created = await _service.CreateStudentAsync(model);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        // PUT: api/students/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, StudentViewModel model)
        {
            if (id != model.Id)
                return BadRequest("Id in URL and body must match");
            var updated = await _service.UpdateStudentAsync(id, model);
            if (!updated)
                return NotFound();
            return NoContent();
        }

        // DELETE: api/students/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _service.DeleteStudentAsync(id);
            if (!deleted)
                return NotFound();
            return NoContent();
        }
    }
}
