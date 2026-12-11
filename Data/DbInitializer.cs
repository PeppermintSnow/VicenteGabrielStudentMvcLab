using StudentMvcLab.Models;

namespace StudentMvcLab.Data;

public static class DbInitializer
{
    public static void Seed(ApplicationDbContext context)
    {
        if (context.Departments.Any())
        {
            return;
        }

        var control = new Department { Name = "Control Team" };
        var information = new Department { Name = "Information Team" };
        var training = new Department { Name = "Training Team" };
        var safety = new Department { Name = "Safety Team" };

        context.Departments.AddRange(control, information, training, safety);
        context.SaveChanges();

        var courses = new List<Course>
        {
            new() { Title = "ADET 101 - Abnormality Containment & Protocols", DepartmentId = control.Id },
            new() { Title = "CTRL 202 - Qliphoth Deterrence Operations", DepartmentId = control.Id },
            new() { Title = "INFO 105 - Enkephalin Yield & Observation Logs", DepartmentId = information.Id },
            new() { Title = "OOP 201 - Object-Oriented E.G.O. Synchronization", DepartmentId = information.Id },
            new() { Title = "TRN 101 - Clerk Survival & Suppression Drills", DepartmentId = training.Id },
            new() { Title = "TRN 210 - Ordeal Response Readiness", DepartmentId = training.Id },
            new() { Title = "SAFE 102 - Sanity Restoration & Regenerator Care", DepartmentId = safety.Id },
            new() { Title = "SAFE 301 - ALEPH-Class Hazard Mitigation", DepartmentId = safety.Id }
        };

        context.Courses.AddRange(courses);
        context.SaveChanges();

        var students = new List<Student>
        {
            new() { Name = "Malkuth", Course = "BS Control Operations", Age = 22 },
            new() { Name = "Yesod", Course = "BS Information Systems", Age = 24 },
            new() { Name = "Hod", Course = "BS Agent Training", Age = 21 },
            new() { Name = "Netzach", Course = "BS Bio-Safety Engineering", Age = 25 },
            new() { Name = "BongBong", Course = "BS Tactical Suppression", Age = 20 },
            new() { Name = "YumYum", Course = "BS Abnormality Research", Age = 21 }
        };

        context.Students.AddRange(students);
        context.SaveChanges();

        var enrollments = new List<Enrollment>
        {
            new() { StudentId = students[0].Id, CourseId = courses[0].Id },
            new() { StudentId = students[0].Id, CourseId = courses[1].Id },
            new() { StudentId = students[1].Id, CourseId = courses[2].Id },
            new() { StudentId = students[1].Id, CourseId = courses[3].Id },
            new() { StudentId = students[2].Id, CourseId = courses[4].Id },
            new() { StudentId = students[2].Id, CourseId = courses[5].Id },
            new() { StudentId = students[3].Id, CourseId = courses[6].Id },
            new() { StudentId = students[3].Id, CourseId = courses[7].Id },
            new() { StudentId = students[4].Id, CourseId = courses[0].Id },
            new() { StudentId = students[4].Id, CourseId = courses[5].Id },
            new() { StudentId = students[5].Id, CourseId = courses[2].Id },
            new() { StudentId = students[5].Id, CourseId = courses[3].Id }
        };

        context.Enrollments.AddRange(enrollments);
        context.SaveChanges();
    }
}
