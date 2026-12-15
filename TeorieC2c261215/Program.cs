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
            Console.ReadKey();
        }

        static int Metoda1()
        {
            return 15;
        }
    }
}
