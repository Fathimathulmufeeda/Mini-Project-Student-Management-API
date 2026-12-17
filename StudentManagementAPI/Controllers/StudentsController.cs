using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagementAPI.Data;
using StudentManagementAPI.DTOs;
using StudentManagementAPI.Models;
using StudentManagementAPI.services;

namespace StudentManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentService _studentService;
      
        public StudentsController(IStudentService studentService)
        {

            _studentService = studentService;
        }
        [HttpPost]
        public IActionResult AddStudent(Student student)
        {
            var result = _studentService.AddStudent(student);
            return Ok(result);
        }
        [HttpGet]
        public IActionResult GetStudents()
        {
            var students = _studentService.GetStudents();
            return Ok(students);
        }

        [HttpGet("dto")]
        public IActionResult Getdto()
        {
            var students = _studentService.Getdto();
            return Ok(students);
        }

        [HttpGet("{id}")]
        public IActionResult GetStudentById(int id)
        {
            var student = _studentService.GetStudentById(id);
            if (student == null)
            {
                return NotFound("student not found");
            }
            return Ok(student);
        }

        [HttpGet("dto/{id}")]
        public IActionResult GetStudentByIddto(int id)
        {
            var student = _studentService.GetStudentByIddto(id);
             
            if (student == null)
            {
                return NotFound("student not found");
            }
            return Ok(student);
        }
        [HttpPut("{id}")]
        public IActionResult UpdateStudent(int id,Student student)
        {
            var result = _studentService.UpdateStudent(id, student);

            if (!result)
            {
                return NotFound("Student not found");
            }

            return Ok("Student updated successfully");
        }
        [HttpDelete("{id}")]
        public IActionResult DeleteStudent(int id)
        {
            var result = _studentService.DeleteStudent(id);

            if (!result)
            {
                return NotFound("Student not found");
            }

            return Ok("Student deleted successfully");

        }

        [HttpGet("search")]
        public IActionResult SearchByName(string name)
        {
            var students = _studentService.SearchByName(name);

            if (students.Count == 0)
            {
                return NotFound("No students found");
            }

            return Ok(students);
        }
        [HttpGet("search-by-course")]
        public IActionResult SearchByCourse(string courseName)
        {
            var students = _studentService.SearchByCourse(courseName);

            if (students.Count == 0)
            {
                return NotFound("No students found");
            }

            return Ok(students);
        }
        [HttpGet("pagination")]
        public IActionResult GetStudents(int pageNumber = 1, int pageSize = 2)
        {
            var students = _studentService.GetStudents(pageNumber, pageSize);

            return Ok(students);
        }

    }
}
