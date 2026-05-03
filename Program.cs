using System;

namespace test_do_while
{
    class Program
    {
        static void Main()
        {
            int temp = 20;

            do
            {
                Console.WriteLine("Temperatura motorului " + temp + "grade");
                temp = temp + 20;
            }while (temp < 100);

        }
    }
}