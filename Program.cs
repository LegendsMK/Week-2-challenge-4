//Defining a structure to hold student information
struct Student
{
    public int Id;
    public string Name;
    public int Physics;
    public int Chemistry;
    public int ComputerApplication;

//Method to calculate total grades for the three subjects
public int CalculateTotal()
    {
        return Physics + Chemistry + ComputerApplication;
    }
//Method to calculate percentage

    public double CalculatePercentage()
    {
        return (double)CalculateTotal() / 3;
    }

//Method to determine Percentile amongst students
public string DeterminePercentile()
    {
        double percentage = CalculatePercentage();

        if (percentage >= 80)
            return "Top 80th to 100th Percentile";
        else if (percentage >= 60)
            return "Top 60th to 79th Percentile";
        else if (percentage >= 40)
            return "Top 40th to 59th Percentile";
        else
            return "Fail";
    }
}

//Actual program
class Program
{
    static void Main(string[] args)
    {
        Student student = new();

        //Read Id no. and name
        Console.Write("Input the Id no. of the student: ");
        student.Id = Convert.ToInt32(Console.ReadLine());

        Console.Write("Input the Name of the student: ");
        student.Name = Console.ReadLine();

        //Read grades for all 3 subjects
        Console.Write("Input the grades for Physics, Chemistry, and Computer Application with a space between each grade and no commas in between: ");
        string[] grades = Console.ReadLine().Split(' ');

        student.Physics = Convert.ToInt32(grades[0]);
        student.Chemistry = Convert.ToInt32(grades[1]);
        student.ComputerApplication = Convert.ToInt32(grades[2]);

        //Display the output
        Console.WriteLine("\nStudent Id no: " + student.Id);
        Console.WriteLine("Name of Student: " + student.Name);
        Console.WriteLine("Physics Grade: " + student.Physics);
        Console.WriteLine("Chemistry Grade: " + student.Chemistry);
        Console.WriteLine("Computer Application Grade: " + student.ComputerApplication);
        Console.WriteLine("Total Grade: " + student.CalculateTotal());
        Console.WriteLine("Percentage: " + student.CalculatePercentage());
        Console.WriteLine("Percentile: " + student.DeterminePercentile());
    }
}