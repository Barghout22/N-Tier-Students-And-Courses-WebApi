using Webapi.DAL.Repo.Abstraction;
using WebApi.BLL.Service.Abstraction;

namespace WebApi.BLL.Service.Implementation
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepo student;
        public StudentService(IStudentRepo studentRepo)
        {
            this.student = studentRepo;
        }
        public Response<Student> Create(Student newStudent)
        {
            try {
                var mapp = new Student(newStudent.FullName, newStudent.Email, newStudent.EnrollmentDate, (int)newStudent.CourseId) ;
                var result = student.Add(mapp);
                if (result)
                {
                    return new Response<Student>(newStudent, null, false);
                }
                return new Response<Student>(null, "problem saving student information", true);

            }
            catch (Exception e)
            {
                return new Response<Student>(null, e.Message, true);
            }
        }

        public Response<Student> Delete(Student deletedStudent)
        {
            try
            {

                var result = student.ToggleStatus(deletedStudent.Id);
                if (result)
                {
                    return new Response<Student>(deletedStudent, null, false);
                }
                return new Response<Student>(null, "problem deleting student", true);
            }
            catch (Exception e)
            {
                return new Response<Student>(null, e.Message, true);
            }
        }

        public Response<List<Student>> GetActiveStudent()
        {
            try {
                var result = student.GetAll(d => d.isDeleted == false);
                return new Response<List<Student>>(result, null, false);
            }
            catch (Exception e)
            {
                return new Response<List<Student>>(null, e.Message, true);
            }
        }

        public Response<Student> GetById(int Id)
        {
            try {

                var result = student.GetById(Id);
                return new Response<Student>(result, null, false);
            }
            catch (Exception e)
            {
                return new Response<Student>(null, e.Message, true);
            }
        }

        public Response<List<Student>> GetInActiveStudent()
        {
            try {

                var result = student.GetAll(d => d.isDeleted == true);
                return new Response<List<Student>>(result, null, false);
            }
            catch (Exception e)
            {
               return new Response<List<Student>>(null, e.Message, true);

            }
        }

        public Response<Student> Update(Student newStudent)
        {
            try {
                var mapp = new Student(newStudent.FullName, newStudent.Email, newStudent.EnrollmentDate, (int)newStudent.CourseId);
                var result = student.Edit(mapp);
                if (result)
                {
                    return new Response<Student>(newStudent, null, false);
                }

                return new Response<Student>(null, "problem saving student info", true);


            }
            catch (Exception e)
            {
                return new Response<Student>(null, e.Message, true);
            }
        }
    }
}
