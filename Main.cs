 class Program
{
     static void Main(string[] args)
    {
        //Using the student list and lookup methods
        Grading grading = new Grading();
        while (true)
        {
        grading.DisplyStudents();
        //asking for a student name
        Console.WriteLine("Please enter any student's name or press Enter to quit:\n");
        string? name = Console.ReadLine();
        //if there was no name the program is going to exit
        if ( string.IsNullOrWhiteSpace(name))
        {
            break;
        }
        //looking up using the normal method
        int? traditionally = grading.GetGradeTraditional(name);
        Maybe<Student> student = grading.FindMaybeStudent(name);
        //Bind calls GetGrade if the student is found
        Maybe<int> grade = grading.FindMaybeStudent(name).Bind(grading.GetGrade);
        if (traditionally.HasValue)
            {
                Console.WriteLine($"Traditional Report: {traditionally.Value}");
            }        
        else
            {
                Console.WriteLine("Traditional Report: Null");
            }
        
        Console.WriteLine($"MaybeMonad Report: {grade}");

        if (student.Hasvalue)
            {
                Console.WriteLine("Student exists.");
            }
        else
            {
                Console.WriteLine("Student is not found.");
            }

        Console.WriteLine();

    }   
    }
}