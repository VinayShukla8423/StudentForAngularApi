using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StudentApi.Models;

namespace StudentApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        static List<Student> students = new List<Student>()
        {
            new Student{ Id=1, Name="Amit", Age=20 }
        };

        // READ
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(students);
        }

        // CREATE
        [HttpPost]
        public IActionResult Post(Student student)
        {
            student.Id = students.Max(x => x.Id) + 1;
            students.Add(student);
            return Ok(student);
        }

        // UPDATE
        [HttpPut("{id}")]
        public IActionResult Put(int id, Student student)
        {
            var data = students.FirstOrDefault(x => x.Id == id);
            if (data == null) return NotFound();

            data.Name = student.Name;
            data.Age = student.Age;

            return Ok(data);
        }

        // DELETE
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var data = students.FirstOrDefault(x => x.Id == id);
            if (data == null) return NotFound();

            students.Remove(data);
            return Ok();
        }
    }
}
