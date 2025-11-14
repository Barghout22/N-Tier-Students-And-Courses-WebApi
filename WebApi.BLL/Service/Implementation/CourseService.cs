using Webapi.DAL.Entities;
using Webapi.DAL.Repo.Abstraction;
using WebApi.BLL.Service.Abstraction;

namespace WebApi.BLL.Service.Implementation
{
    public class CourseService : ICourseService
    {
        private readonly ICourseRepo course;
        public CourseService(ICourseRepo courseRepo)
        {
            this.course = courseRepo;
        }
        public Response<Course> Create(Course newCourse)
        {
            try {
                var mapp = new Course(newCourse.Name, newCourse.Description, newCourse.Level);
                var result = course.Add(mapp);
                if (result)
                {
                    return new Response<Course>(newCourse, null, false);
                }
                return new Response<Course>(null, "problem saving course information", true);
            } catch (Exception e)
            {
                return new Response<Course>(null, e.Message, true);
            }
        }

        public Response<Course> Delete(Course deletedCourse)
        {
            try {

                var result = course.ToggleStatus(deletedCourse.Id);
                if (result)
                {
                    return new Response<Course>(deletedCourse, null, false);
                }
                return new Response<Course>(null, "problem deleting course", true);

            }
            catch (Exception e)
            {
                return new Response<Course>(null, e.Message, true);
            }
        }

        public Response<List<Course>> GetActiveCourse()
        {
            try {

                var result = course.GetAll(d => d.isDeleted == false);
                return new Response<List<Course>>(result, null, false);
            }
            catch (Exception e)
            {
                return new Response<List<Course>>(null, e.Message, true);
            }
        }

        public Response<Course> GetById(int Id)
        {
            try {
                var result = course.GetById(Id);
                return new Response<Course>(result, null, false);

            }
            catch (Exception e)
            {
                return new Response<Course>(null, e.Message, true);
            }
        }

        public Response<List<Course>> GetInActiveCourse()
        {
            try {
                var result = course.GetAll(d => d.isDeleted == true);
                return new Response<List<Course>>(result, null, false);

            }
            catch (Exception e)
            {
                return new Response<List<Course>>(null, e.Message, true);
            }
        }

        public Response<Course> Update(Course newCourse)
        {
            try {
                var mapp = new Course(newCourse.Name, newCourse.Description, newCourse.Level);
                var result = course.Edit(mapp);
                if (result)
                {
                    return new Response<Course>(newCourse, null, false);
                }

                return new Response<Course>(null, "problem saving course info", true);


            }
            catch (Exception e)
            {
                return new Response<Course>(null, e.Message, true);
            }
        }
    }
}
