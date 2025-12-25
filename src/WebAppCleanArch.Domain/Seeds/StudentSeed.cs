using WebAppCleanArch.Domain.Entities;

namespace WebAppCleanArch.Domain.Seeds;

public static class StudentSeed
{
    public static List<Student> Students()
    {
        List<Student> students = new List<Student>();

        var student = new Student
        {
            Name = "Billy",
            Email = "billy@example.com",
            Age = 26,
            Courses = new List<Course>
            {
                new Course { Name = "Math" },
                new Course { Name = "Comp. Science" },
                new Course { Name = "Software Engineering" },
            },
        };

        students.Add(student);
        return students;
    }
}
