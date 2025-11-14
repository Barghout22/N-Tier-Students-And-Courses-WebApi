using Webapi.DAL.Database;

namespace Webapi.DAL.Repo.Implementation
{
    public class StudentRepo : IStudentRepo
    {
        private readonly StudentCourseCrudContext Db;
        public StudentRepo(StudentCourseCrudContext Db)
        {
            this.Db = Db;
        }

        public bool Add(Student student)
        {
            try
            {
                var result = Db.students.Add(student);
                Db.SaveChanges();
                if (result.Entity.Id > 0)
                {
                    return true;
                }
                return false;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public bool Edit(Student student)
        {
            try
            {
                var oldStudent = Db.students.Where(std=> std.Id == student.Id).FirstOrDefault();
                if (oldStudent != null)
                {
                    var result = oldStudent.Update(student.FullName,student.Email,student.EnrollmentDate,(int)student.CourseId);
                    if (result)
                    {
                        Db.SaveChanges();
                        return true;
                    }
                }
                return false;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public List<Student> GetAll(Expression<Func<Student, bool>>? Filter = null)
        {
            try
            {
                if (Filter != null)
                {
                    var result = Db.students.Where(Filter).ToList();
                    return result;
                }
                else
                {
                    var result = Db.students.ToList();
                    return result;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public Student GetById(int Id)
        {
            try
            {

                var result = Db.students.FirstOrDefault(e => e.Id == Id);
                return result;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public bool ToggleStatus(int Id)
        {
            try
            {
                var emp = Db.students.Where(std => std.Id == Id).FirstOrDefault();
                if (emp != null)
                {
                    var result = emp.ToggleStatus();
                    if (result)
                    {
                        Db.SaveChanges();
                        return true;
                    }
                }
                return false;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
