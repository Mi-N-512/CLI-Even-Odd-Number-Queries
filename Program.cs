using System.Linq;
namespace LINQ_Example_GPT
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Sample data
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

            // LINQ query to find even numbers (Query Syntax)
            var evenNumbersQuery = from number in numbers
                                   where number % 2 == 0
                                   select number;

            // LINQ query to find even numbers (Method Syntax)
            var oddNumbersMethod = numbers.Where(number => number % 2 != 0);

            // Output results
            Console.WriteLine("Even Numbers (Query Syntax):");
            foreach (var number in evenNumbersQuery)
            {
                Console.WriteLine(number);
            }

            Console.WriteLine("\nOdd Numbers (Method Syntax):");
            foreach (var number in oddNumbersMethod)
            {
                Console.WriteLine(number);
            }
        }
    }
}
