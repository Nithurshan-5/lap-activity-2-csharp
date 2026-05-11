namespace Activity_06
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a year: ");
            string input = Console.ReadLine();

            if (int.TryParse(input, out int year))
            {
                if ((year % 4 == 0 && year % 100 != 0) || (year % 400 == 0))
                {
                    Console.WriteLine("It is a leap year.");
                }
                else
                {
                    Console.WriteLine("It is not a leap year.");
                }
            }
            else
            {
                Console.WriteLine("Invalid input!");
            }
        }
    }
}
