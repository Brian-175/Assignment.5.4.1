class Program
{
    static void Main(string[] args)
    {
        Digit(1234);

    }

    static void Digit(int x)
    {
        if (x > 0)
        {
            int remainder = x % 10;
            x /= 10;
            Digit(x);
            Console.Write(remainder + " ");
        }
    }
}
