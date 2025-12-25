using WebAppCleanArch.Domain.Seeds;
using WebAppCleanArch.Infrastructure.Persistence.Context;

namespace WebAppCleanArch.Infrastructure.Persistence;

public class AppDbInitializer
{
    public static void Initialize(AppDbContext context)
    {
        var initializer = new AppDbInitializer();
        initializer.SeedAsync(context).GetAwaiter().GetResult();
    }

    private async Task SeedAsync(AppDbContext context)
    {
        context.Database.EnsureCreated();
        await SeedStudentAsync(context);
    }

    private async Task SeedStudentAsync(AppDbContext context)
    {
        var students = StudentSeed.Students();

        foreach (var item in students)
        {
            var student = await context.Students.FindAsync(item.Id);
            if (student == null)
            {
                context.Students.Add(entity: item);
                await context.SaveChangesAsync();
            }
        }
    }
}
