namespace ConsoleApp4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello");
            Console.WriteLine("cleen per small $25");
            Console.WriteLine("cleen per large $35");
            Console.WriteLine("Sales tax rate is 6%");
            Console.WriteLine("Enter per number small");
            int small = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine($"Price : {small * 25}");
            Console.WriteLine("Enter per number large");
            int large = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine($"Price : {large * 35}");
            int cost = large * 35 + small * 25;
            double tax = 0.06;
            double taxamouent = cost * tax;
            double totalcost = cost + taxamouent;
            Console.WriteLine($"cost : {large * 35 + small * 25}");
            Console.WriteLine($"taxamouent {taxamouent}");
            Console.WriteLine($"Total Cost : {totalcost}");

        }
    }
}
