using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class InvertirPalabras
    {
        public static void Ejecutar()
        {
            Console.WriteLine("Inserta una oracion: ");
            string[] oracion = Console.ReadLine().Split(' ');

            string nuevaOracion = string.Join(" ", oracion.Reverse());

            Console.WriteLine(nuevaOracion);
        }
    }
}
