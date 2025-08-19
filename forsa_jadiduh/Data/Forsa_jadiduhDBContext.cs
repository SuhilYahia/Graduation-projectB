using forsa_jadiduh.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient; // الاسم الصحيح
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore.SqlServer;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Design;

namespace forsa_jadiduh.Data

{
    public class Forsa_jadiduhDBContext : DbContext
    {
        // Constructor: فقط تمرير خيارات الاتصال (DbContextOptions)
        public Forsa_jadiduhDBContext(DbContextOptions<Forsa_jadiduhDBContext> options)
            : base(options)
        {
        }

        // تعريف الـ DbSets للكيانات المختلفة
        public DbSet<User> Users { get; set; }
        public DbSet<Applicant> Applicants { get; set; }
        public DbSet<SavedJobs> applicant_Jobs { get; set; }
        public DbSet<Collage> Collages { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Employment> Employments { get; set; }
        public DbSet<Job> Jobs { get; set; }
        public DbSet<Majore> Majores { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<SystemAdmin> systemAdmins { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // تطبيق القيود والعلاقات

            //base.OnModelCreating(modelBuilder);

            // أضف باقي العلاقات بناءً على تعريفات الجدول.



        }


    }



}
