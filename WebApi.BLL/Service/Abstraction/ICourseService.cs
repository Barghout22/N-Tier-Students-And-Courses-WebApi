namespace WebApi.BLL.Service.Abstraction
{
    public interface ICourseService
    {
        Response<List<Course>> GetActiveCourse();
        Response<List<Course>> GetInActiveCourse();
        Response<Course> GetById(int Id);
        Response<Course> Create(Course course);
        Response<Course> Update(Course course);
        Response<Course> Delete(Course course);
    }
}
