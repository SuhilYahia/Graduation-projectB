using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace forsa_jadiduh.Models;

public partial class NewForsaContext : DbContext
{
    public NewForsaContext()
    {
    }

    public NewForsaContext(DbContextOptions<NewForsaContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Applicant> Applicants { get; set; }

    public virtual DbSet<Collage> Collage { get; set; }

    public virtual DbSet<Course> Courses { get; set; }

    public virtual DbSet<Employment> Employments { get; set; }

    public virtual DbSet<Job> Jobs { get; set; }

    public virtual DbSet<Majore> Majores { get; set; }

    public virtual DbSet<Notification> Notifications { get; set; }
    public virtual DbSet<SavedJobs> SavedJobs { get; set; }

    public virtual DbSet<SystemAdmin> SystemAdmins { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=S\\SQLEXPRESS;Database=New_forsa; TrustServerCertificate=True;Trusted_Connection=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Applicant>(entity =>
        {
            entity.HasKey(e => e.Aid).HasName("PK__Applican__C69007C8336EEE80");

            entity.ToTable("Applicant");

            entity.Property(e => e.Aid).HasColumnName("AID");
            entity.Property(e => e.UserId).HasColumnName("UserID");
            entity.Property(e => e.JID).HasColumnName("JID");
            entity.Property(e => e.status).HasColumnName("status");
            entity.Property(e => e.AppliedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.HasOne(d => d.User).WithMany(p => p.Applicants)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_Applicant_Users");
            entity.HasOne(d => d.Job).WithMany(p => p.Applicants)
               .HasForeignKey(d => d.JID)
               .HasConstraintName("FK_Applicant_Job");
        });

    
        modelBuilder.Entity<Collage>(entity =>
        {
            entity.HasKey(e => e.Cid).HasName("PK__Collage__C1F8DC592D1C4C43");
            entity.ToTable("Collage");
            entity.Property(e => e.Cid).HasColumnName("CID");

            entity.Property(e => e.Collage_name)
                .IsRequired()
                .HasMaxLength(50)
                .HasColumnName("Collage_name");
            entity.Property(e => e.Email)
                .HasMaxLength(200);
            entity.Property(e => e.C_profile)
               .HasMaxLength(255)
               .HasColumnName("C_profile");
            entity.Property(e => e.Phone)
                .HasMaxLength(20);

            entity.Property(e => e.Location)
                .HasMaxLength(200);
            entity.Property(e => e.status).HasDefaultValue(false);


            entity.Property(e => e.Password)
                .HasMaxLength(100);
        });

        modelBuilder.Entity<Course>(entity =>
        {
            entity.HasKey(e => e.Coid).HasName("PK__Course__AA1D381DFE9611B4");

            entity.ToTable("Course");

            entity.Property(e => e.Coid).HasColumnName("COID");
            entity.Property(e => e.CourseName)
                .HasMaxLength(15)
                .HasColumnName("course_name");
            entity.Property(e => e.Mid).HasColumnName("MID");

            entity.HasOne(d => d.MidNavigation).WithMany(p => p.Courses)
                .HasForeignKey(d => d.Mid)
                .HasConstraintName("M_Course");
        });

        modelBuilder.Entity<Employment>(entity =>
        {
            entity.HasKey(e => e.Eid).HasName("PK__Employme__C190170B9EAE3D72");

            entity.ToTable("Employment");

            entity.HasIndex(e => e.Phone, "UQ__Employme__B43B145F5501B060").IsUnique();

            entity.Property(e => e.Eid).HasColumnName("EID");
            entity.Property(e => e.E_information)
                .HasMaxLength(255)
                .HasColumnName("E_information");
            entity.Property(e => e.E_profile)
                .HasMaxLength(255)
                .HasColumnName("E_profile");
            entity.Property(e => e.Employment_location)
                .HasMaxLength(50)
                .HasColumnName("Employment_location");
            entity.Property(e => e.Employment_name)
                .HasMaxLength(50)
                .HasColumnName("Employment_name");
            entity.Property(e => e.Email)
                .HasMaxLength(50)
                .HasColumnName("Email");
            entity.Property(e => e.Phone)
                .HasMaxLength(13)
                .HasColumnName("phone");
            entity.Property(e => e.Password)
                .HasMaxLength(255)
                .HasColumnName("Password");
            entity.Property(e => e.UserID).HasColumnName("UserID");
            entity.Property(e => e.Status).HasDefaultValue(false);

            entity.HasOne(d => d.User).WithMany(p => p.Employments)
                .HasForeignKey(d => d.UserID)
                .HasConstraintName("FK_Employment_Users");
        });

        modelBuilder.Entity<Job>(entity =>
        {
            entity.HasKey(e => e.JID).HasName("PK__Job__C4DD21B53F888B72");

            entity.ToTable("Job");

            entity.Property(e => e.JID).HasColumnName("JID");
            entity.Property(e => e.AdditionalRequirements).HasMaxLength(255);
            entity.Property(e => e.Cid).HasColumnName("CID");
            entity.Property(e => e.Description_job)
                .HasMaxLength(255)
                .HasColumnName("Description_job");
            entity.Property(e => e.Eid).HasColumnName("EID");
            entity.Property(e => e.job_name)
                .HasMaxLength(100)
                .HasColumnName("job_name");
            entity.Property(e => e.Maxsalary).HasColumnType("decimal(20, 2)");
            entity.Property(e => e.Minsalary).HasColumnType("decimal(20, 2)");
            entity.Property(e => e.WorkType)
              .HasMaxLength(255)
              .HasColumnName("WorkType");
            entity.Property(e => e.Location)
              .HasMaxLength(255)
              .HasColumnName("Location");
            entity.HasOne(d => d.CidNavigation).WithMany(p => p.Jobs)
                .HasForeignKey(d => d.Cid)
                .HasConstraintName("CID_Job");

            entity.HasOne(d => d.EidNavigation).WithMany(p => p.Jobs)
                .HasForeignKey(d => d.Eid)
                .HasConstraintName("fk_EID");
        });

        modelBuilder.Entity<Majore>(entity =>
        {
            entity.HasKey(e => e.Mid).HasName("PK__Majore__C797348A9C6BDDD2");

            entity.ToTable("Majore");

            entity.Property(e => e.Mid).HasColumnName("MID");
            entity.Property(e => e.Cid).HasColumnName("CID");
            entity.Property(e => e.MajoreName)
                .HasMaxLength(20)
                .HasColumnName("Majore_name");
            entity.Property(e => e.UserId).HasColumnName("UserID");

            entity.HasOne(d => d.CidNavigation).WithMany(p => p.Majores)
                .HasForeignKey(d => d.Cid)
                .HasConstraintName("C_Majore");

            entity.HasOne(d => d.User).WithMany(p => p.Majores)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("fk_User");
        });

        modelBuilder.Entity<Notification>(entity =>
        {
            entity.HasKey(e => e.Nid).HasName("PK__Notifica__C7DEC333583755BB");

            entity.ToTable("Notification");

            entity.Property(e => e.Nid).HasColumnName("NID");
            entity.Property(e => e.Aid).HasColumnName("AID");
            entity.Property(e => e.Cid).HasColumnName("CID");
            entity.Property(e => e.Content)
                .HasMaxLength(255)
                .HasColumnName("content");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Eid).HasColumnName("EID");
            entity.Property(e => e.UserID).HasColumnName("UserID");
            entity.Property(e => e.IsRead)
                            .HasMaxLength(255)
                            .HasColumnName("IsRead");

            entity.HasOne(d => d.CidNavigation).WithMany(p => p.Notifications)
                .HasForeignKey(d => d.Cid)
                .HasConstraintName("C_Collage");

            entity.HasOne(d => d.UserIDNavigation).WithMany(p => p.Notifications)
              .HasForeignKey(d => d.UserID)
              .HasConstraintName("FK_Notification_Users");

            entity.HasOne(d => d.EidNavigation).WithMany(p => p.Notifications)
                .HasForeignKey(d => d.Eid)
                .HasConstraintName("N_Employment");
        });

        modelBuilder.Entity<SavedJobs>(entity =>
        {
            entity.HasKey(e => new { e.Aid }).HasName("PK__Applican__C69007C8FF77F7BF");

            entity.ToTable("SavedJobs");

            entity.Property(e => e.JID).HasColumnName("JID");

            entity.Property(e => e.UserID).HasColumnName("UserID");
            entity.Property(e => e.CID).HasColumnName("CID");
            entity.Property(e => e.EID).HasColumnName("EID");

            entity.HasOne(d => d.JObSaveJob).WithMany(p => p.SavedJobs)
              .HasForeignKey(d => d.JID)
              .HasConstraintName("FK__Applicant_J__JID__66603565");

            entity.HasOne(d => d.UserSaveJob).WithMany(p => p.SavedJobs)
              .HasForeignKey(d => d.UserID)
              .HasConstraintName("fkuser");

            entity.HasOne(d => d.CollageSaveJob).WithMany(p => p.SavedJobs)
              .HasForeignKey(d => d.CID)
              .HasConstraintName("fkCollage");

            entity.HasOne(d => d.EidSaveJob).WithMany(p => p.SavedJobs)
               .HasForeignKey(d => d.EID)
               .HasConstraintName("fkEmp");

        });


        modelBuilder.Entity<SystemAdmin>(entity =>
        {

            entity.HasKey(e => e.Id).HasName("PK__SystemAdmin__3214EC07");

            entity.ToTable("SystemAdmin");

            entity.Property(e => e.Id)
                .HasColumnName("Id");

            entity.Property(e => e.Email)
                .IsRequired()
                .HasMaxLength(200)
                .HasColumnName("email");

            entity.Property(e => e.Password)
                .IsRequired()
                .HasMaxLength(100)
                .HasColumnName("password");

            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(100)
                .HasColumnName("name");

            entity.Property(e => e.Phone)
                .HasMaxLength(20)
                .HasColumnName("phone");

            entity.Property(e => e.CID)
                .HasColumnName("CID");

            entity.Property(e => e.EID)
                .HasColumnName("EID");

            entity.Property(e => e.UserID)
                .HasColumnName("UserID");
            entity.Property(e => e.A_profile)
               .HasMaxLength(255)
               .HasColumnName("A_profile");

            entity.HasOne(d => d.College)
                .WithMany()
                .HasForeignKey(d => d.CID)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(d => d.Employment)
                .WithMany()
                .HasForeignKey(d => d.EID)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(d => d.User)
                .WithMany()
                .HasForeignKey(d => d.UserID)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__Users__1788CCACAFC3EEB5");

            entity.HasIndex(e => e.Username, "UQ__Users__536C85E4832F0FB2").IsUnique();

            entity.HasIndex(e => e.Email, "UQ__Users__A9D105341A5FEEEF").IsUnique();

            entity.Property(e => e.UserId).HasColumnName("UserID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.U_profile)
               .HasMaxLength(255)
               .HasColumnName("U_profile");
            entity.Property(e => e.Email).HasMaxLength(200);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.LastLogin).HasColumnType("datetime");
            entity.Property(e => e.PasswordHash).HasMaxLength(128);
            entity.Property(e => e.Phone).HasMaxLength(20);
            entity.Property(e => e.Username).HasMaxLength(100);
            entity.Property(entity => entity.Qualifications).HasMaxLength(200);
            entity.Property(entity => entity.Skills).HasMaxLength(200);
            entity.Property(entity => entity.Experiences).HasMaxLength(200);
            entity.Property(entity => entity.Majore_name).HasMaxLength(200);
            entity.Property(e => e.Cv).HasMaxLength(255);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
