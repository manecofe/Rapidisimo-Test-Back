using AcademicRegistry.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AcademicRegistry.Infrastructure.Persistence;

public class AcademicDbContext : DbContext
{
    public AcademicDbContext(DbContextOptions<AcademicDbContext> options) : base(options) {}

    public DbSet<Student> Students => Set<Student>();
    public DbSet<Professor> Professors => Set<Professor>();
    public DbSet<Subject> Subjects => Set<Subject>();
    public DbSet<Enrollment> Enrollments => Set<Enrollment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Student>(b =>
        {
            b.Property(p => p.Name).IsRequired().HasMaxLength(120);
            b.Property(p => p.Email).IsRequired().HasMaxLength(160);
            b.HasIndex(p => p.Email).IsUnique();
            // Use CURRENT_TIMESTAMP for broader MySQL compatibility (Aiven may reject UTC_TIMESTAMP in default clause)
            b.Property(p => p.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP(6)");
            b.Property(p => p.UpdatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP(6)");
        });

        modelBuilder.Entity<Professor>(b =>
        {
            b.Property(p => p.Name).IsRequired();
            b.HasIndex(p => p.Name).IsUnique();
        });

        modelBuilder.Entity<Subject>(b =>
        {
            b.Property(p => p.Name).IsRequired();
            b.HasIndex(p => p.Name).IsUnique();
            b.Property(p => p.Credits).HasDefaultValue(3);
            b.HasOne(p => p.Professor).WithMany(p => p.Subjects).HasForeignKey(p => p.ProfessorId);
        });

        modelBuilder.Entity<Enrollment>(b =>
        {
            b.HasIndex(e => new { e.StudentId, e.SubjectId }).IsUnique();
            b.HasOne(e => e.Student).WithMany(s => s.Enrollments).HasForeignKey(e => e.StudentId).OnDelete(DeleteBehavior.Cascade);
            b.HasOne(e => e.Subject).WithMany(s => s.Enrollments).HasForeignKey(e => e.SubjectId);
        });

        // Seed data (Professors and Subjects)
        var professors = new[]
        {
            new Professor { Id = 1, Name = "Prof. Gomez" },
            new Professor { Id = 2, Name = "Prof. Lopez" },
            new Professor { Id = 3, Name = "Prof. Smith" },
            new Professor { Id = 4, Name = "Prof. Chen" },
            new Professor { Id = 5, Name = "Prof. Alvarez" }
        };
        modelBuilder.Entity<Professor>().HasData(professors);

        var subjects = new[]
        {
            new Subject { Id = 1, Name = "Matemáticas I", ProfessorId = 1, Credits = 3 },
            new Subject { Id = 2, Name = "Programación I", ProfessorId = 1, Credits = 3 },
            new Subject { Id = 3, Name = "Física I", ProfessorId = 2, Credits = 3 },
            new Subject { Id = 4, Name = "Química I", ProfessorId = 2, Credits = 3 },
            new Subject { Id = 5, Name = "Historia Universal", ProfessorId = 3, Credits = 3 },
            new Subject { Id = 6, Name = "Inglés Técnico", ProfessorId = 3, Credits = 3 },
            new Subject { Id = 7, Name = "Bases de Datos", ProfessorId = 4, Credits = 3 },
            new Subject { Id = 8, Name = "Algoritmos", ProfessorId = 4, Credits = 3 },
            new Subject { Id = 9, Name = "Estadística", ProfessorId = 5, Credits = 3 },
            new Subject { Id = 10, Name = "Redes I", ProfessorId = 5, Credits = 3 }
        };
        modelBuilder.Entity<Subject>().HasData(subjects);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        foreach (var entry in ChangeTracker.Entries<Student>())
        {
            if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAt = DateTime.UtcNow;
            }
        }
        return base.SaveChangesAsync(cancellationToken);
    }
}
