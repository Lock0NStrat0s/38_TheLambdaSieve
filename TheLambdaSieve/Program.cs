namespace TheLambdaSieve;

class Program
{
    static void Main(string[] args)
    {
        Console.Write(
            "Please select sieve filter\n1. Even Numbers\n2. Positive Numbers\n3. Multiple of Ten\nYour Selection: ");
        int.TryParse(Console.ReadLine(), out int usrInput);

        int num;
        do
        {
            Console.Write("Enter Number to test: ");
            int.TryParse(Console.ReadLine(), out num);

            Sieve sieve = usrInput switch
            {
                1 => new Sieve(n => n % 2 == 0),
                2 => new Sieve(n => n > 0),
                3 => new Sieve(n => n % 10 == 0),
                _ => throw new ArgumentOutOfRangeException()
            };

            Console.WriteLine(sieve.IsGood(num) ? "PASS" : "FAIL");
        } while (num != 0);
    }
}