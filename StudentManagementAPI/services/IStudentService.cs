using StudentManagementAPI.DTOs;
using StudentManagementAPI.Models;

namespace StudentManagementAPI.services
{
    public interface IStudentService
    {
        Student AddStudent(Student student);
        List<Student> GetStudents();
        List<StudentResponseDTO> Getdto();
        Student? GetStudentById(int id);
        StudentResponseDTO? GetStudentByIddto(int id);
        bool UpdateStudent(int id, Student student);
        bool DeleteStudent(int id);
        List<Student> SearchByName(string name);
        List<Student> SearchByCourse(string courseName);
        List<Student> GetStudents(int pageNumber, int pageSize);
    }
}