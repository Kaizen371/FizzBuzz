namespace FizzBuzz;

class Program
{
    static void Main(string[] args)
    {
        string FizzBuzz(int n){
            if(n % 3 == 0 && n % 5 == 0)
            {
                return "fizzbuzz";
            }
            else if (n % 3 == 0)
            {
                return "fizz";
            }
            else if (n % 5 == 0)
            {
                return "buzz";
            }

            return "buzzfizz";
        }

        Console.WriteLine(FizzBuzz(3));
        Console.WriteLine(FizzBuzz(5));
        Console.WriteLine(FizzBuzz(15));


    }
}