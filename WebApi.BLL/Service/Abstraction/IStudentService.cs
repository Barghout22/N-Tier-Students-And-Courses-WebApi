namespace WebApi.BLL.Service.Abstraction
{
    public interface IStudentService
    {
        Response<List<Student>> GetActiveStudent();
        Response<List<Student>> GetInActiveStudent();
        Response<Student> GetById(int Id);
        Response<Student> Create(Student student);
        Response<Student> Update(Student student);
        Response<Student> Delete(Student student);
    }
}
