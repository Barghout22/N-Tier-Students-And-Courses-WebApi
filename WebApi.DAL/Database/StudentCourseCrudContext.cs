namespace Webapi.DAL.Database
{
    public class StudentCourseCrudContext:DbContext
    {

        public StudentCourseCrudContext(DbContextOptions<StudentCourseCrudContext> options)
            : base(options)
        {
        }

        public DbSet<Student> students { get; set; }
        public DbSet<Course> courses { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Course>()
                .Property(c => c.Level)
                .HasConversion<string>();
        }
    }
}
