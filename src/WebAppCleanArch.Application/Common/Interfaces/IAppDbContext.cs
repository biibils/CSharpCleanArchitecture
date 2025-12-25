using Microsoft.EntityFrameworkCore;
using WebAppCleanArch.Domain.Entities;

namespace WebAppCleanArch.Application.Common.Interfaces;

public interface IAppDbContext
{
    public DbSet<Student> Students { get; set; }
    public DbSet<Course> Courses { get; set; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
