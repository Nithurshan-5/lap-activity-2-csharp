namespace Activity_02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter student score (0-100): ");

            string input = Console.ReadLine();

            if (int.TryParse(input, out int score))
            {
                if (score >= 0 && score <= 100)
                {
                    // Grade checking
                    if (score >= 90)
                    {
                        Console.WriteLine("Grade: A");
                    }
                    else if (score >= 80)
                    {
                        Console.WriteLine("Grade: B");
                    }
                    else if (score >= 70)
                    {
                        Console.WriteLine("Grade: C");
                    }
                    else if (score >= 60)
                    {
                        Console.WriteLine("Grade: D");
                    }
                    else
                    {
                        Console.WriteLine("Grade: F");
                    }
                }
                else
                {
                    Console.WriteLine("Invalid score! Enter between 0 and 100.");
                }
            }
            else
            {
                Console.WriteLine("Invalid input! Please enter a number.");
            }

        }
    }
}
