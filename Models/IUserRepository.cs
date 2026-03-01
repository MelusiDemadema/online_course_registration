namespace Online_Course_Registration_System.Models
{
    // ABSTRACTION: Interface defining a contract for user operations
    public interface IUserRepository
    {
        User? Authenticate(string identifier, string password, string role);
        bool RegisterStudent(Student student);
        bool RegisterAdmin(Admin admin);
        bool EmailExists(string email);
        bool StudentIdExists(string studentId);
        List<Student> GetAllStudents();
        Student? GetStudentById(int id);
    }
}
