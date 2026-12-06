namespace Assignment4._3._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string customerId;
            string customerName;
            int units;

            decimal rate;
            decimal amount;
            decimal surcharge = 0;
            decimal totalAmount;


            Console.Write("Enter Customer ID: ");
            customerId = Console.ReadLine() ?? "";

            Console.Write("Enter Customer Name: ");
            customerName = Console.ReadLine() ?? "";

            Console.Write("Enter Units Consumed: ");

            if (!int.TryParse(Console.ReadLine(), out units) || units < 0)
            {
                Console.WriteLine("Invalid number of units.");
                return;
            }

            Console.WriteLine("\nCustomer Information");
            if (units < 200)
            {
                rate = 1.20m;
            }
            else if (units < 400)
            {
                rate = 1.50m;
            }
            else if (units < 600)
            {
                rate = 1.80m;
            }
            else
            {
                rate = 2.00m;
            }

            // Calculate the electricity charge
            amount = units * rate;

            if (amount > 400)
            {
                surcharge = amount * 0.15m;
            }
            totalAmount = amount + surcharge;

            Console.WriteLine("\nELECTRICITY BILL");
            Console.WriteLine("--------------------------------");

            Console.WriteLine($"Customer ID: {customerId}");
            Console.WriteLine($"Customer Name: {customerName}");
            Console.WriteLine($"Units Consumed: {units}");
            Console.WriteLine($"Charge Per Unit: ${rate:F2}");
            Console.WriteLine($"Amount Charges: ${amount:F2}");
            Console.WriteLine($"Surcharge: ${surcharge:F2}");
            Console.WriteLine($"Total Amount: ${totalAmount:F2}");
        }
    }
}
