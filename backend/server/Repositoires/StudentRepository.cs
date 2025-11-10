using Microsoft.Identity.Client;
using server.Models;
using server.DTOs;
using server.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http.HttpResults;


namespace server.Repositoires
{
    public class StudentRepository : IStudentRepository
    {

        private readonly AppDbContext StudentDbContext;


        public StudentRepository(AppDbContext StudentDbContext)
        {
            this.StudentDbContext = StudentDbContext;
        }

        public List<Student> GetAllStudent()
        {
            var StudentDetails = StudentDbContext.Students.AsNoTracking().ToList();
            return StudentDetails;
        }

        public Student UpdateUser(StudentUpdateDTO ReqData)
        {
            var UpdatedStudentDetails = StudentDbContext.Students.FirstOrDefault(s => s.Id == ReqData.Id);

            UpdatedStudentDetails.FirstName = ReqData.FirstName;
            UpdatedStudentDetails.LastName = ReqData.LastName;
            UpdatedStudentDetails.Address = ReqData.Address;
            UpdatedStudentDetails.PhoneNumber = ReqData.PhoneNumber;
            UpdatedStudentDetails.Fees = ReqData.Fees;
            UpdatedStudentDetails.Image = ReqData.Image;

            StudentDbContext.SaveChanges();


            return UpdatedStudentDetails;
        }

        public Student CreateUser(StudentCreateDTO ReqData)
        {
            var CreateStudentData = new Student
            {
                FirstName = ReqData.FirstName,
                Address = ReqData.Address,
                LastName = ReqData.LastName,
                Fees = ReqData.Fees,
                Image = ReqData.Image,
                PhoneNumber = ReqData.PhoneNumber,
                EnrollmentDate = DateTime.Now
            };

            var CreateStudentInDb = StudentDbContext.Add(CreateStudentData);
            StudentDbContext.SaveChanges();

            return (CreateStudentData);
        }


        public bool DeleteUser(int id)
        {

            var student = StudentDbContext.Students.FirstOrDefault(s => s.Id == id);

            if (student == null)
            {
                return false;
            }

            StudentDbContext.Students.Remove(student);
            StudentDbContext.SaveChanges();

            return true;
        }
    }
}