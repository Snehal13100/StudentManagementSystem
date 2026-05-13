using StudentManagement.Model.Entities;

namespace StudentManagement.Service.Interfaces
{
    public interface IStudentService
    {
        Task<List<Student>> GetAllStudents();

        Task<Student> GetStudentById(int id);

        Task<Student> AddStudent(Student student);

        Task<Student> UpdateStudent(Student student);

        Task<bool> DeleteStudent(int id);
    }
}