using System;
namespace i64
{
    class Program
    {
        static void Main(string[] args)
        {
            float tal = 0, exponent = 0;
            try
            {
                Console.WriteLine("Skriv in basen");
                tal = Int32.Parse(Console.ReadLine());
                Console.WriteLine("Skriv in exponenten");
                exponent = Int32.Parse(Console.ReadLine());
            }
            catch
            {

            }
            



            Console.WriteLine((float)upphöj(tal, exponent));

        }
        static float upphöj(float bas, float exponent)
        {
            bool negativ = false;
            float sum = 1;
            if(exponent < 0)
            {
                negativ = true;
                exponent *= -1;
            }
            else
            {
                negativ = false;
            }

                for (int i = 0; i < exponent; i++)
                {
                    if (!negativ)
                        sum *= bas;
                    else if (negativ)
                        sum /= bas;
                }
            return sum;
        }
    }
}