using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main()
        {
            Console.WriteLine("Elige ejercicio:");
            Console.WriteLine("1. Palíndromo");
            Console.WriteLine("2. Numero par");
            Console.WriteLine("3. Validar numero positivo / negativo");
            Console.WriteLine("4. Validar correo electronico");

            Console.Write("Opción: ");

            string opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    palindromo.Ejecutar();
                    break;
                case "2":
                    numeroPar.Ejecutar();
                    break;
                case "3":
                    ValidarNumeroPos.Ejecutar();
                    break;
                case "4":
                    ValidarCorreo.Ejecutar();
                    break;
                case "5":
                    InvertirPalabras.Ejecutar();
                    break;
                default:
                    Console.Error.WriteLine("Opcion invalida");
                    break;
            }
        }
    }
}
