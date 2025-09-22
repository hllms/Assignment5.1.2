namespace Assignment5._1._2
{
    internal class Program
    {
        static int SumAllDigitsInNumber(int number)
        {
            int totalSum = 0;
            while (number > 0)
            {
                int digit = number % 10;
                totalSum += digit;
                number /= 10;
            }
            return totalSum;
        }
        static void Main(string[] args)
        {
            int num = 123456;
            Console.WriteLine(SumAllDigitsInNumber(num));
        }
    }
}
