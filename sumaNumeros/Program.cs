using System;

namespace SumaNumeros
{
    class Program
    {

        static void Main(string[] args)
        {
            Console.WriteLine("CALCULADORA");
            Console.WriteLine("Digite el Primer Numero");
            int PrimerNumero = int.Parse(Console.ReadLine());

            Console.WriteLine("Digite el Seguno Numero");
            int SegundoNumero = int.Parse(Console.ReadLine());

            int suma = PrimerNumero + SegundoNumero;
            Console.WriteLine("El resultado es: " + suma);
            Console.ReadKey();

        }


    }


}