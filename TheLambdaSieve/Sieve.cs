namespace TheLambdaSieve;

public class Sieve
{
    public Func<int, bool> Op;

    public Sieve(Func<int, bool> operation)
    {
        Op = operation;
    }

    public bool IsGood(int number)
    {
        return Op.Invoke(number);
    }
}