
namespace Webapi.DAL.Repo.Implementation
{
    public class CourseRepo : ICourseRepo
    {
        private readonly StudentCourseCrudContext Db;
        public CourseRepo(StudentCourseCrudContext Db)
        {
            this.Db = Db;
        }
        public bool Add(Course course)
        {
            try
            {
                var result = Db.courses.Add(course);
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

        public bool Edit(Course course)
        {
            try
            {
                var oldcourse = Db.courses.Where(crs => crs.Id == course.Id).FirstOrDefault();
                if (oldcourse != null)
                {
                    var result = oldcourse.Update(course.Name, course.Description, course.Level);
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

        public List<Course> GetAll(Expression<Func<Course, bool>>? Filter = null)
        {
            try
            {
                if (Filter != null)
                {
                    var result = Db.courses.Where(Filter).ToList();
                    return result;
                }
                else
                {
                    var result = Db.courses.ToList();
                    return result;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public Course GetById(int Id)
        {
            try
            {

                var result = Db.courses.FirstOrDefault(e => e.Id == Id);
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
                var emp = Db.courses.Where(crs => crs.Id == Id).FirstOrDefault();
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
