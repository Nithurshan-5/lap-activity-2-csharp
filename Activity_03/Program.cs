namespace Activity_03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Ask user for weight
            Console.Write("Enter your weight in kilograms: ");
            string weightInput = Console.ReadLine();

            // Ask user for height
            Console.Write("Enter your height in meters: ");
            string heightInput = Console.ReadLine();

            // Convert inputs to double

            if (double.TryParse(heightInput, out double height) && double.TryParse(weightInput, out double weight))
            {
                // BMI Formula
                double bmi = weight / (height * height);

                // Display BMI
                Console.WriteLine("Your BMI is: " + bmi);

                // BMI Category
                if (bmi < 18.5)
                {
                    Console.WriteLine("Category: Underweight");
                }
                else if (bmi >= 18.5 && bmi <= 24.9)
                {
                    Console.WriteLine("Category: Normal weight");
                }
                else if (bmi >= 25 && bmi <= 29.9)
                {
                    Console.WriteLine("Category: Overweight");
                }
                else
                {
                    Console.WriteLine("Category: Obesity");
                }
            }
            else
            {
                Console.WriteLine("Invalid input! Please enter numbers only.");
            }
        }
    }
}
