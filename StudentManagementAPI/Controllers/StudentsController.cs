using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagementAPI.Data;
using StudentManagementAPI.DTOs;
using StudentManagementAPI.Models;

namespace StudentManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly AppDbContext _context;
        public StudentsController(AppDbContext context)
        {
            _context = context;
        }
        [HttpPost]
        public IActionResult AddStudent(Student student)
        {
            _context.Students.Add(student);
            _context.SaveChanges();

            return Ok(student);
        }
        [HttpGet]
        public IActionResult GetStudents()
        {
            var students = _context.Students.ToList();
            return Ok(students);
        }

        [HttpGet("dto")]
        public IActionResult Getdto()
        {
            var students = _context.Students
                .Select(s => new StudentResponseDTO
                {
                    Id = s.Id,
                    Name=s.Name,
                    Age=s.Age,
                    DOB=s.DOB,
                    Email=s.Email,
                    Phone=s.Phone,
                    CourseId=s.CourseId
                }).ToList();
            return Ok(students);
        }

        [HttpGet("{id}")]
        public IActionResult GetStudentById(int id)
        {
            var student = _context.Students.Find(id);
            if (student == null)
            {
                return NotFound("student not found");
            }
            return Ok(student);
        }

        [HttpGet("dto/{id}")]
        public IActionResult GetStudentByIddto(int id)
        {
            var student = _context.Students
                .Where(s => s.Id == id)
                .Select(s => new StudentResponseDTO
                {
                    Id=s.Id,
                    Name = s.Name,
                    Age = s.Age,
                    DOB = s.DOB,
                    Email = s.Email,
                    Phone = s.Phone,
                    CourseId = s.CourseId
                }).FirstOrDefault();
            if (student == null)
            {
                return NotFound("student not found");
            }
            return Ok(student);
        }
        [HttpPut("{id}")]
        public IActionResult UpdateStudent(int id,Student student)
        {
            var existingStudent= _context.Students.Find(id);
            if(existingStudent == null)
            {
                return NotFound("student not found");
            }
            existingStudent.Name = student.Name;
            existingStudent.Age = student.Age;
            existingStudent.DOB = student.DOB;
            existingStudent.Email = student.Email;
            existingStudent.Phone = student.Phone;
            existingStudent.Password = student.Password;
            existingStudent.CourseId = student.CourseId;

            _context.SaveChanges();
            return Ok(student);
        }
        [HttpDelete("{id}")]
        public IActionResult DeleteStudent(int id)
        {
            var student= _context.Students.Find(id);
            if(student== null)
            {
                return NotFound("student not found");
            }
            _context.Students.Remove(student);
            _context.SaveChanges();
            return Ok("student deleted successfully");

        }

        [HttpGet("search")]
        public IActionResult SearchByName(string name)
        {
            var students = _context.Students
                .Where(s => s.Name.Contains(name)).ToList();
            if (students.Count==0)
            {
                return NotFound("no student");
            }
            return Ok(students);
        }
        [HttpGet("search-by-course")]
        public IActionResult SearchByCourse(string courseName)
        {
            var students = _context.Students
                .Where(s => s.Course.CourseName.Contains(courseName))
                .ToList();

            return Ok(students);
        }
        [HttpGet("pagination")]
        public IActionResult GetStudents(int pageNumber = 1, int pageSize = 2)
        {
            var students = _context.Students
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return Ok(students);
        }

    }
}
