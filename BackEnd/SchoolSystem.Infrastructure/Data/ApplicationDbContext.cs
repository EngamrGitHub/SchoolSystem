namespace SchoolSystem.Infrastructure.Data;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SchoolSystem.Core.Entities;
using SchoolSystem.Application.Interfaces;

public class ApplicationDbContext : DbContext
{
    private readonly ITenantService _tenantService;
    private readonly IConfiguration _configuration;

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, ITenantService tenantService, IConfiguration configuration) : base(options)
    {
        _tenantService = tenantService;
        _configuration = configuration;
    }

    public DbSet<School> Schools { get; set; } = null!;
    public DbSet<AcademicYear> AcademicYears { get; set; } = null!;
    public DbSet<Stage> Stages { get; set; } = null!;
    public DbSet<Class> Classes { get; set; } = null!;
    public DbSet<Section> Sections { get; set; } = null!;
    public DbSet<Subject> Subjects { get; set; } = null!;
    public DbSet<Parent> Parents { get; set; } = null!;
    public DbSet<Student> Students { get; set; } = null!;
    public DbSet<Enrollment> Enrollments { get; set; } = null!;
    public DbSet<Teacher> Teachers { get; set; } = null!;
    public DbSet<SubjectAssign> SubjectAssignments { get; set; } = null!;
    public DbSet<Exam> Exams { get; set; } = null!;
    public DbSet<Grade> Grades { get; set; } = null!;
    public DbSet<YearlyGrade> YearlyGrades { get; set; } = null!;
    public DbSet<HalfYearExam> HalfYearExams { get; set; } = null!;
    public DbSet<GradeEdit> GradeEdits { get; set; } = null!;
    public DbSet<Attendance> Attendances { get; set; } = null!;
    public DbSet<YearlyActivity> YearlyActivities { get; set; } = null!;
    public DbSet<Fees> Fees { get; set; } = null!;
    public DbSet<Reward> Rewards { get; set; } = null!;
    
    // Security and Misc
    public DbSet<User> Users { get; set; } = null!;
    public DbSet<Role> Roles { get; set; } = null!;
    public DbSet<Permission> Permissions { get; set; } = null!;
    public DbSet<RolePermission> RolePermissions { get; set; } = null!;
    public DbSet<SeatNumber> SeatNumbers { get; set; } = null!;
    public DbSet<Employee> Employees { get; set; } = null!;
    public DbSet<StudentSubject> StudentSubjects { get; set; } = null!;
    public DbSet<ExamCommittee> ExamCommittees { get; set; } = null!;

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (optionsBuilder.IsConfigured) return;

        var tenantConnectionString = _tenantService.GetConnectionString();
        if (!string.IsNullOrEmpty(tenantConnectionString))
        {
            optionsBuilder.UseSqlServer(tenantConnectionString);
        }
        else
        {
            // Fallback to master DB (used for Auth operations like Login/Register)
            var masterConn = _configuration.GetConnectionString("MasterDbConnection");
            if (!string.IsNullOrEmpty(masterConn))
                optionsBuilder.UseSqlServer(masterConn);
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure Many-to-Many for Student-Subject (Existing)
        modelBuilder.Entity<StudentSubject>()
            .HasOne(ss => ss.Student)
            .WithMany(s => s.StudentSubjects)
            .HasForeignKey(ss => ss.StudentId);

        modelBuilder.Entity<StudentSubject>()
            .HasOne(ss => ss.Subject)
            .WithMany(s => s.StudentSubjects)
            .HasForeignKey(ss => ss.SubjectId);

        // Configure Many-to-Many for Role-Permission
        modelBuilder.Entity<RolePermission>()
            .HasKey(rp => new { rp.RoleId, rp.PermissionId });
        
        modelBuilder.Entity<RolePermission>()
            .HasOne(rp => rp.Role)
            .WithMany(r => r.RolePermissions)
            .HasForeignKey(rp => rp.RoleId);

        modelBuilder.Entity<RolePermission>()
            .HasOne(rp => rp.Permission)
            .WithMany(p => p.RolePermissions)
            .HasForeignKey(rp => rp.PermissionId);

        // Cascade delete configuration (optional but good practice to handle explicitly if needed)
        // For example, when a Class is deleted, Sections should be deleted.
        modelBuilder.Entity<Section>()
            .HasOne(s => s.Class)
            .WithMany(c => c.Sections)
            .HasForeignKey(s => s.ClassId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Class>()
            .HasOne(c => c.Stage)
            .WithMany(s => s.Classes)
            .HasForeignKey(c => c.StageId)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<Attendance>()
            .HasOne(a => a.Subject)
            .WithMany(s => s.Attendances)
            .HasForeignKey(a => a.SubjectId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<SubjectAssign>()
            .HasOne(sa => sa.Subject)
            .WithMany(s => s.SubjectAssignments)
            .HasForeignKey(sa => sa.SubjectId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Grade>()
            .HasOne(g => g.Subject)
            .WithMany(s => s.Grades)
            .HasForeignKey(g => g.SubjectId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<GradeEdit>()
            .HasOne(ge => ge.Subject)
            .WithMany()
            .HasForeignKey(ge => ge.SubjectId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<HalfYearExam>()
            .HasOne(hye => hye.Exam)
            .WithMany()
            .HasForeignKey(hye => hye.ExamId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Enrollment>()
            .HasOne(e => e.Section)
            .WithMany()
            .HasForeignKey(e => e.SectionId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Exam>()
            .HasOne(e => e.Section)
            .WithMany()
            .HasForeignKey(e => e.SectionId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<YearlyGrade>()
            .HasOne(yg => yg.Section)
            .WithMany()
            .HasForeignKey(yg => yg.SectionId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<YearlyActivity>()
            .HasOne(ya => ya.Section)
            .WithMany()
            .HasForeignKey(ya => ya.SectionId)
            .OnDelete(DeleteBehavior.Restrict);

        // Decimal/Float precision for Grade scores
        modelBuilder.Entity<Grade>()
            .Property(g => g.WrittenScore).HasColumnType("float");
        modelBuilder.Entity<Grade>()
            .Property(g => g.PracticalScore).HasColumnType("float");
        modelBuilder.Entity<Grade>()
            .Property(g => g.TotalScore).HasColumnType("float");

        modelBuilder.Entity<Fees>()
            .Property(f => f.Amount).HasColumnType("float");
            
        modelBuilder.Entity<Reward>()
            .Property(r => r.Amount).HasColumnType("float");

        // ExamCommittee Supervisor relationships
        modelBuilder.Entity<ExamCommittee>()
            .HasOne(c => c.Supervisor)
            .WithMany()
            .HasForeignKey(c => c.SupervisorId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ExamCommittee>()
            .HasOne(c => c.Supervisor2)
            .WithMany()
            .HasForeignKey(c => c.Supervisor2Id)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
