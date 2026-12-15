using System.Diagnostics;

namespace TeorieC2c261215
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            Debug.WriteLine("pomocny");
            Trace.WriteLine("trace");
            Console.WriteLine( Metoda1());
            Console.WriteLine(Metoda2());
            Console.ReadKey();
        }

        static int Metoda1()
        {
            return 15;
        }

        static int Metoda2()
        {
            return 25;
        }
        static int Metoda3()
        {
            return 35;
        }
    }
}
