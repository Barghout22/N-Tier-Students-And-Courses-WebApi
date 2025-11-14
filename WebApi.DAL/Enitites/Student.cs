using System.ComponentModel.DataAnnotations.Schema;

namespace Webapi.DAL.Entities
{
    public class Student
    {
        public Student() { }
        public Student(string fullName, string email, DateTime enrollmentDate, int courseId)
        {
            FullName = fullName;
            Email = email;
            EnrollmentDate = enrollmentDate;
            CourseId = courseId;
        }

         public int    Id { get;  set; }
        public string FullName { get;set; }
        public string Email { get; set; }
        public DateTime EnrollmentDate { get; set; }
        [ForeignKey("AssignedCourse")]
        public int? CourseId { get; set; }
        public virtual Course? AssignedCourse { get;set; }
        public bool isDeleted { get; set; } = false;


        public bool Update(string fullName, string email, DateTime enrollmentDate,int courseId)
        {
            FullName = fullName;
            Email = email;
            EnrollmentDate = enrollmentDate;
            CourseId = courseId;
            return true;
        }
        public bool ToggleStatus()
        {
            isDeleted = !isDeleted;
            return true;
        }
    }
}
