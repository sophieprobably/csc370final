public class Grading
{
    //creating students for our program
    private readonly List<Student> students = new List<Student>
    {
        new Student("Sarah", 90),
        new Student("Ryan", null),
        new Student("Talal", 0),
        new Student("Christopher", 100)
    };

    //searching for a student by its name, regardless of upper-lower cases
    private Student? FindStudent(string name)
    {
        foreach (Student student in students)
        {
            if (string.Equals(student.Name, name, StringComparison.OrdinalIgnoreCase))
            {
                return student;
            }
        }
        //nothing found
        return null;
    }
    //traditional lookup without Monad Maybe
    public int? GetGradeTraditional(string name)
    {
        Student? student = FindStudent(name);

        if (student == null)
        {
            return null;
        }

        return student.Grade;
    }
    //giving some if a student found on the list, or giving none if it's missing
    public Maybe<Student> FindMaybeStudent(string name)
    {
        Student? student = FindStudent(name);

        if (student == null)
        {
            return Maybe<Student>.None();
        }

        return Maybe<Student>.Some(student);

    }
    //Bind calls this method after a student is found
    public Maybe<int> GetGrade(Student student)
    {
        if (student.Grade.HasValue)
        {
            return Maybe<int>.Some(student.Grade.Value);
        }

        return Maybe<int>.None();
    }

    public void DisplyStudents()
    {
        Console.WriteLine("Current students: ");

        foreach (Student student in students)
        {
            Console.WriteLine(student.Name);
        }
    }
}