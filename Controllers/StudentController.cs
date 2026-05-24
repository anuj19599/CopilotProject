using Microsoft.AspNetCore.Mvc;
using CopilotProject.Models;
using Microsoft.AspNetCore.JsonPatch;

namespace CopilotProject.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class StudentController : ControllerBase
    {
        //Hii
        // In-memory sample data store
        private static readonly List<Student> Students = new()
        {
            new Student { Id = 1, Name = "Alice Johnson", Email = "alice@example.com", Mobile = "1234567890", Course = "Computer Science" },
            new Student { Id = 2, Name = "Bob Smith", Email = "bob@example.com", Mobile = "0987654321", Course = "Mechanical Engineering" }
        };

        [HttpGet]
        public ActionResult<IEnumerable<Student>> GetAll()
        {
            return Ok(Students);
        }

        [HttpGet("{id}")]
        public ActionResult<Student> Get(int id)
        {
            var student = Students.FirstOrDefault(s => s.Id == id);
            if (student == null) return NotFound();
            return Ok(student);
        }

        // Note: single Get by id endpoint is defined above. Duplicate removed.

        [HttpPost]
        public ActionResult<Student> Create(Student student)
        {
            var nextId = Students.Any() ? Students.Max(s => s.Id) + 1 : 1;
            student.Id = nextId;
            Students.Add(student);
            return CreatedAtAction(nameof(Get), new { id = student.Id }, student);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, Student updated)
        {
            var student = Students.FirstOrDefault(s => s.Id == id);
            if (student == null) return NotFound();

            student.Name = updated.Name;
            student.Email = updated.Email;
            student.Mobile = updated.Mobile;
            student.Course = updated.Course;

            return NoContent();
        }

        // PATCH: apply a partial update using JsonPatchDocument
        [HttpPatch("{id}")]
        public IActionResult Patch(int id, [FromBody] Microsoft.AspNetCore.JsonPatch.JsonPatchDocument<Student> patch)
        {
            if (patch == null) return BadRequest();

            var student = Students.FirstOrDefault(s => s.Id == id);
            if (student == null) return NotFound();

            // Create a copy to apply the patch to and validate before committing
            var studentToPatch = new Student
            {
                Id = student.Id,
                Name = student.Name,
                Email = student.Email,
                Mobile = student.Mobile,
                Course = student.Course
            };

            patch.ApplyTo(studentToPatch, ModelState);
            if (!ModelState.IsValid) return BadRequest(ModelState);

            // Commit changes
            student.Name = studentToPatch.Name;
            student.Email = studentToPatch.Email;
            student.Mobile = studentToPatch.Mobile;
            student.Course = studentToPatch.Course;

            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var student = Students.FirstOrDefault(s => s.Id == id);
            if (student == null) return NotFound();

            Students.Remove(student);
            return NoContent();
        }
    }
}
