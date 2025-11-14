namespace Webapi.DAL.Repo.Abstraction
{
    public  interface IStudentRepo
    {
        public bool Add(Student student);
        public bool Edit(Student student);
        public bool ToggleStatus(int Id);
        public Student GetById(int Id);
        public List<Student> GetAll(Expression<Func<Student, bool>>? Filter = null);
    }
}
