namespace Activity_05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Base ticket price
            double basePrice = 12.50;

            // Ask user age
            Console.Write("Enter your age: ");
            string ageInput = Console.ReadLine();

            // Ask student status
            Console.Write("Are you a student? (yes/no): ");
            string studentInput = Console.ReadLine();

            int age;

            // Validate age input
            if (int.TryParse(ageInput, out age))
            {
                double finalPrice;

                // Child or Senior Discount (50%)
                if (age <= 12 || age >= 65)
                {
                    finalPrice = basePrice * 0.5;

                    Console.WriteLine("50% discount applied.");
                }

                // Student Discount (25%)
                else if (studentInput.ToLower() == "yes")
                {
                    finalPrice = basePrice * 0.75;

                    Console.WriteLine("25% student discount applied.");
                }

                // No Discount
                else
                {
                    finalPrice = basePrice;

                    Console.WriteLine("No discount applied.");
                }

                // Print final ticket price
                Console.WriteLine("Final Ticket Price: $" + finalPrice.ToString("F2"));

            }
            else
            {
                Console.WriteLine("Invalid age input!");
            }
        }
    }
}
