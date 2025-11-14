

namespace Webapi.DAL.Repo.Abstraction
{
    public interface ICourseRepo
    {
        public bool Add(Course course);
        public bool Edit(Course course);
        public bool ToggleStatus(int Id);
        public Course GetById(int Id);
        public List<Course> GetAll(Expression<Func<Course, bool>>? Filter = null);
    }
}
