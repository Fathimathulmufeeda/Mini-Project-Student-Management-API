using Microsoft.AspNetCore.Http.HttpResults;
using StudentManagementAPI.Data;
using StudentManagementAPI.DTOs;
using StudentManagementAPI.Models;

namespace StudentManagementAPI.services
{
    public class StudentService: IStudentService
    {
        private readonly AppDbContext _context;
        public StudentService(AppDbContext context)
        {
            _context = context;
        }

        public Student AddStudent(Student student)
        {
            _context.Students.Add(student);
            _context.SaveChanges();
            return student;
        }
        public List<Student> GetStudents()
        {
            var students = _context.Students.ToList();
            return students;
        }

        public List<StudentResponseDTO> Getdto()
        {
            var students = _context.Students
                .Select(s => new StudentResponseDTO
                {
                    Id = s.Id,
                    Name = s.Name,
                    Age = s.Age,
                    DOB = s.DOB,
                    Email = s.Email,
                    Phone = s.Phone,
                    CourseId = s.CourseId
                }).ToList();
            return students;
        
        }
        public Student? GetStudentById(int id)
        {
            var student = _context.Students.Find(id);
            return student;
        }
        public StudentResponseDTO? GetStudentByIddto(int id)
        {
            var student = _context.Students
               .Where(s => s.Id == id)
               .Select(s => new StudentResponseDTO
               {
                   Id = s.Id,
                   Name = s.Name,
                   Age = s.Age,
                   DOB = s.DOB,
                   Email = s.Email,
                   Phone = s.Phone,
                   CourseId = s.CourseId
               }).FirstOrDefault();
            return student;
        }
        public bool UpdateStudent(int id, Student student)
        {
            var existingStudent = _context.Students.Find(id);
            if (existingStudent == null)
            {
                return false;
            }
            existingStudent.Name = student.Name;
            existingStudent.Age = student.Age;
            existingStudent.DOB = student.DOB;
            existingStudent.Email = student.Email;
            existingStudent.Phone = student.Phone;
            existingStudent.Password = student.Password;
            existingStudent.CourseId = student.CourseId;

            _context.SaveChanges();
            return true;
        }
        public bool DeleteStudent(int id)
        {
            var student = _context.Students.Find(id);

            if (student == null)
            {
                return false;
            }

            _context.Students.Remove(student);

            _context.SaveChanges();

            return true;
        }
        public List<Student> SearchByName(string name)
        {
            var students = _context.Students
                .Where(s => s.Name.Contains(name))
                .ToList();

            return students;
        }
        public List<Student> SearchByCourse(string courseName)
        {
            var students = _context.Students
                .Where(s => s.Course.CourseName.Contains(courseName))
                .ToList();

            return students;
        }
        public List<Student> GetStudents(int pageNumber, int pageSize)
        {
            var students = _context.Students
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return students;
        }

    }
}
