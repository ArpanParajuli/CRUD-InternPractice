using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using server.Models;
using server.DTOs;
using server.Repositoires;


namespace server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class StudentController : ControllerBase
    {
        private readonly IStudentRepository StudentRepository;
        public StudentController(IStudentRepository StudentRepository)
        {
            this.StudentRepository = StudentRepository;
        }
        
        [HttpGet]
        public IActionResult Index()
        {
            var studentDetails = StudentRepository.GetAllStudent();
            return Ok(studentDetails);
        }


        [HttpPost("create-student")]
        public IActionResult CreateStudent([FromBody] StudentCreateDTO ReqData)
        {
            var CreatedUserData = StudentRepository.CreateUser(ReqData);

            return Ok(CreatedUserData);
        }


        [HttpPut("update-student")]
        public IActionResult UpdateStudent([FromBody] StudentUpdateDTO ReqData)
        {
            var UpdatedStudent = StudentRepository.UpdateUser(ReqData);
            return Ok(UpdatedStudent);
        }


        [HttpDelete("delete-student/{id}")]
        public IActionResult DeleteStudent(int id)
        {
            var isDeleteStudent = StudentRepository.DeleteUser(id);
            return Ok(isDeleteStudent);
        }


    }

}


