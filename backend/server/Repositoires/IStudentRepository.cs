using server.Models;
using server.DTOs;
using server.Data;


namespace server.Repositoires
{
    public interface IStudentRepository
    {
        Student CreateUser(StudentCreateDTO ReqData);
        List<Student> GetAllStudent();
        Student UpdateUser(StudentUpdateDTO ReqData);

        bool DeleteUser(int id);
    }
}