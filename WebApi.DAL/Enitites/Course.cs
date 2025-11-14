namespace Webapi.DAL.Entities
{
    public enum CourseLevel
    {
        Beginner,
        Intermediate,
        Advanced
    }
    public class Course
    {
        public Course() { }
        public Course(string name,string description,CourseLevel level)
        {
            Name = name;
            Description = description;
            Level = level;
        }
        public int Id { get;  set; }
        public string Name { get;set; }
        public string? Description { get; set; }
        public CourseLevel Level { get; set; }
        public virtual  IEnumerable<Student> Students { get; set; }
        public bool isDeleted { get; set; } = false;

        public bool Update(string name,string description,CourseLevel level)
        {
            Name = name;
            Description = description;
            Level = level;
            return true;
        }
        public bool ToggleStatus()
        {
            isDeleted = !isDeleted;
            return true;
        }
    }
}
