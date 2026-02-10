using GradebookApp;

public static class Program
{
    public static void Main(string[] args)
    {
        Gradebook gradebook = new Gradebook();
        bool running = true;

        while (running)
        {
            Console.WriteLine("--- Gradebook App:");
            Console.WriteLine("1. Add Grade (ex. 100)");
            Console.WriteLine("2. Add Multiple Grades (ex. 50, 75, 40)");
            Console.WriteLine("3. Get Average of Grades");
            Console.WriteLine("4. Get Highest Grade");
            Console.WriteLine("5. Get Lowest Grade");
            Console.WriteLine("6. Clear Gradebook");
            Console.WriteLine("7. Exit Gradebook");

            Console.Write("Your selection: ");
            string selection = Console.ReadLine() ?? "";

            switch (selection)
            {
                case "1":
                    Console.Write("Enter grade to add: ");
                    double grade = double.TryParse(Console.ReadLine(), out double g) ? g : -1;
                    gradebook.AddGrade(grade);
                    break;
                case "2":
                    Console.Write("Add grades: ");
                    string grades = Console.ReadLine() ?? "";
                    gradebook.AddGrade(grades.Split(",").Select(double.Parse).ToList());
                    break;
                case "3":
                    Console.WriteLine($"Average of grades: {gradebook.GetAverage():N2}");
                    break;
                case "4":
                    Console.WriteLine($"Highest grade: {gradebook.GetHigest():N2}");
                    break;
                case "5":
                    Console.WriteLine($"Lowest Grade: {gradebook.GetLowest():N2}");
                    break;
                case "6":
                    gradebook.Clear();
                    break;
                case "7":
                    running = false;
                    break;
                default:
                    Console.WriteLine("Invalid selection.");
                    break;
            }
        }

        Console.WriteLine("Goodbye.");
    }
}