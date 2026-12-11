using Microsoft.EntityFrameworkCore;
using RajuTrainingInstitute.Models;

namespace RajuTrainingInstitute.Data;

public class InstituteDbContext(DbContextOptions<InstituteDbContext> options) : DbContext(options)
{
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<Enrollment> Enrollments => Set<Enrollment>();
    public DbSet<Trainer> Trainers => Set<Trainer>();
    public DbSet<ContactMessage> ContactMessages => Set<ContactMessage>();
}
