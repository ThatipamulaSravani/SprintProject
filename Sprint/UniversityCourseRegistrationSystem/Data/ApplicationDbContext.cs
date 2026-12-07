using System.Collections.Generic;
using System.Reflection.Emit;
using Constants;
using Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, string>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<AcademicTerm> AcademicTerms => Set<AcademicTerm>();
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<CoursePrerequisite> CoursePrerequisites => Set<CoursePrerequisite>();
    public DbSet<CourseBatch> CourseBatches => Set<CourseBatch>();
    public DbSet<BatchSchedule> BatchSchedules => Set<BatchSchedule>();
    public DbSet<StudentCompletedCourse> StudentCompletedCourses => Set<StudentCompletedCourse>();
    public DbSet<EnrollmentRequest> EnrollmentRequests => Set<EnrollmentRequest>();
    public DbSet<EnrollmentHistoryLog> EnrollmentHistoryLogs => Set<EnrollmentHistoryLog>();
    public DbSet<NotificationLog> NotificationLogs => Set<NotificationLog>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Map Identity tables to exact ERD names: Users, Roles, UserRoles
        builder.Entity<ApplicationUser>(e =>
        {
            e.ToTable("Users");
            e.Property(u => u.FullName).HasMaxLength(150).IsRequired();
            e.Property(u => u.StudentRollNumber).HasMaxLength(50);
            e.Property(u => u.Email).HasMaxLength(256).IsRequired();
            e.Property(u => u.IsActive).HasDefaultValue(true);
            e.Property(u => u.CreatedAt).HasDefaultValueSql("GETUTCDATE()");

            e.HasIndex(u => u.Email).IsUnique().HasDatabaseName("UQ_Users_Email");
            e.HasIndex(u => u.StudentRollNumber)
                .IsUnique()
                .HasFilter("[StudentRollNumber] IS NOT NULL")
                .HasDatabaseName("UX_Users_StudentRollNumber");
        });

        builder.Entity<ApplicationRole>(e =>
        {
            e.ToTable("Roles");
        });

        builder.Entity<IdentityUserRole<string>>(e =>
        {
            e.ToTable("UserRoles");
        });

        // AcademicTerms
        builder.Entity<AcademicTerm>(e =>
        {
            e.ToTable("AcademicTerms", t =>
                t.HasCheckConstraint("CK_TermDates", "[RegistrationEndDate] > [RegistrationStartDate]"));
            e.HasKey(t => t.TermId);
            e.Property(t => t.TermName).HasMaxLength(100).IsRequired();
            e.Property(t => t.IsActive).HasDefaultValue(true);
            e.HasIndex(t => t.TermName).IsUnique().HasDatabaseName("UQ_AcademicTerms_TermName");
        });

        // Courses
        builder.Entity<Course>(e =>
        {
            e.ToTable("Courses", t =>
                t.HasCheckConstraint("CK_Courses_Credits", "[Credits] > 0"));
            e.HasKey(c => c.CourseId);
            e.Property(c => c.CourseCode).HasMaxLength(20).IsRequired();
            e.Property(c => c.CourseTitle).HasMaxLength(200).IsRequired();
            e.Property(c => c.Description).HasMaxLength(1000);
            e.Property(c => c.IsActive).HasDefaultValue(true);
            e.HasIndex(c => c.CourseCode).IsUnique().HasDatabaseName("UQ_Courses_CourseCode");
        });

        // CoursePrerequisites
        builder.Entity<CoursePrerequisite>(e =>
        {
            e.ToTable("CoursePrerequisites", t =>
                t.HasCheckConstraint("CK_NoSelfPrerequisite", "[CourseId] <> [RequiredCourseId]"));
            e.HasKey(cp => new { cp.CourseId, cp.RequiredCourseId });

            e.HasOne(cp => cp.Course)
                .WithMany(c => c.Prerequisites)
                .HasForeignKey(cp => cp.CourseId)
                .OnDelete(DeleteBehavior.NoAction);

            e.HasOne(cp => cp.RequiredCourse)
                .WithMany(c => c.RequiredForCourses)
                .HasForeignKey(cp => cp.RequiredCourseId)
                .OnDelete(DeleteBehavior.NoAction);
        });

        // CourseBatches
        builder.Entity<CourseBatch>(e =>
        {
            e.ToTable("CourseBatches", t =>
                t.HasCheckConstraint("CK_CapacityLimit", "[MaxCapacity] > 0 AND [EnrolledCount] >= 0 AND [EnrolledCount] <= [MaxCapacity]"));
            e.HasKey(cb => cb.BatchId);
            e.Property(cb => cb.BatchCode).HasMaxLength(50).IsRequired();
            e.Property(cb => cb.InstructorName).HasMaxLength(150).IsRequired();
            e.Property(cb => cb.EnrolledCount).HasDefaultValue(0);
            e.Property(cb => cb.RequiresManualApproval).HasDefaultValue(false);
            e.Property(cb => cb.RowVersion).IsRowVersion();

            e.HasIndex(cb => new { cb.TermId, cb.BatchCode })
                .IsUnique()
                .HasDatabaseName("UQ_Term_BatchCode");

            e.HasOne(cb => cb.Course)
                .WithMany(c => c.CourseBatches)
                .HasForeignKey(cb => cb.CourseId)
                .OnDelete(DeleteBehavior.NoAction);

            e.HasOne(cb => cb.Term)
                .WithMany(t => t.CourseBatches)
                .HasForeignKey(cb => cb.TermId)
                .OnDelete(DeleteBehavior.NoAction);
        });

        // BatchSchedules
        builder.Entity<BatchSchedule>(e =>
        {
            e.ToTable("BatchSchedules", t =>
                t.HasCheckConstraint("CK_ValidTimeSlot", "[EndTime] > [StartTime] AND [DayOfWeek] BETWEEN 0 AND 6"));
            e.HasKey(bs => bs.ScheduleId);
            e.Property(bs => bs.RoomNumber).HasMaxLength(50).IsRequired();

            e.HasOne(bs => bs.Batch)
                .WithMany(cb => cb.Schedules)
                .HasForeignKey(bs => bs.BatchId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // StudentCompletedCourses
        builder.Entity<StudentCompletedCourse>(e =>
        {
            e.ToTable("StudentCompletedCourses");
            e.HasKey(scc => scc.CompletionId);
            e.Property(scc => scc.Grade).HasMaxLength(10).IsRequired();

            e.HasIndex(scc => new { scc.StudentId, scc.CourseId })
                .IsUnique()
                .HasDatabaseName("UQ_Student_CompletedCourse");

            e.HasOne(scc => scc.Student)
                .WithMany(u => u.CompletedCourses)
                .HasForeignKey(scc => scc.StudentId)
                .OnDelete(DeleteBehavior.NoAction);

            e.HasOne(scc => scc.Course)
                .WithMany(c => c.CompletedByStudents)
                .HasForeignKey(scc => scc.CourseId)
                .OnDelete(DeleteBehavior.NoAction);
        });

        // EnrollmentRequests
        builder.Entity<EnrollmentRequest>(e =>
        {
            e.ToTable("EnrollmentRequests", t =>
                t.HasCheckConstraint("CK_EnrollmentRequests_Status",
                    "[Status] IN ('Draft', 'Submitted', 'PendingReview', 'Confirmed', 'Rejected', 'Withdrawn')"));
            e.HasKey(er => er.EnrollmentId);
            e.Property(er => er.SubmissionIdentifier).HasMaxLength(100).IsRequired();
            e.Property(er => er.Status).HasMaxLength(30).HasDefaultValue(EnrollmentStatuses.Draft).IsRequired();
            e.Property(er => er.DecisionReason).HasMaxLength(500);
            e.Property(er => er.JsonBlobUrl).HasMaxLength(500);
            e.Property(er => er.EvidenceBlobUrl).HasMaxLength(500);

            e.HasIndex(er => er.SubmissionIdentifier)
                .IsUnique()
                .HasDatabaseName("UQ_EnrollmentRequests_SubmissionIdentifier");

            e.HasIndex(er => new { er.StudentId, er.BatchId })
                .IsUnique()
                .HasFilter("[Status] IN ('Submitted', 'PendingReview', 'Confirmed')")
                .HasDatabaseName("UX_ActiveStudentBatchEnrollment");

            e.HasOne(er => er.Student)
                .WithMany(u => u.EnrollmentRequests)
                .HasForeignKey(er => er.StudentId)
                .OnDelete(DeleteBehavior.NoAction);

            e.HasOne(er => er.Batch)
                .WithMany(cb => cb.EnrollmentRequests)
                .HasForeignKey(er => er.BatchId)
                .OnDelete(DeleteBehavior.NoAction);

            e.HasOne(er => er.ReviewedByAdmin)
                .WithMany(u => u.ReviewedRequests)
                .HasForeignKey(er => er.ReviewedByAdminId)
                .OnDelete(DeleteBehavior.NoAction);
        });

        // EnrollmentHistoryLogs
        builder.Entity<EnrollmentHistoryLog>(e =>
        {
            e.ToTable("EnrollmentHistoryLogs");
            e.HasKey(h => h.HistoryId);
            e.Property(h => h.PreviousStatus).HasMaxLength(30);
            e.Property(h => h.NewStatus).HasMaxLength(30).IsRequired();
            e.Property(h => h.Remarks).HasMaxLength(500);
            e.Property(h => h.ChangedAt).HasDefaultValueSql("GETUTCDATE()");

            e.HasOne(h => h.Enrollment)
                .WithMany(er => er.HistoryLogs)
                .HasForeignKey(h => h.EnrollmentId)
                .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(h => h.ChangedByUser)
                .WithMany(u => u.ChangedHistoryLogs)
                .HasForeignKey(h => h.ChangedByUserId)
                .OnDelete(DeleteBehavior.NoAction);
        });

        // NotificationLogs
        builder.Entity<NotificationLog>(e =>
        {
            e.ToTable("NotificationLogs");
            e.HasKey(n => n.NotificationId);
            e.Property(n => n.RecipientEmail).HasMaxLength(256).IsRequired();
            e.Property(n => n.Subject).HasMaxLength(250).IsRequired();
            e.Property(n => n.DeliveryStatus).HasMaxLength(50).IsRequired();
            e.Property(n => n.SentAt).HasDefaultValueSql("GETUTCDATE()");

            e.HasOne(n => n.Enrollment)
                .WithMany(er => er.NotificationLogs)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
