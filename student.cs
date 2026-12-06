// a class to store students' name and their grades
public class Student
{
    public string Name {get;}
    public int? Grade {get;}

    // setting the name and grade when creating a student
    public Student(string name, int? grade)
    {
        Name = name;
        Grade = grade;
    }
}