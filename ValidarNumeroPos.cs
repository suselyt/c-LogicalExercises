using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class ValidarNumeroPos
    {
        public static void Ejecutar()
        {
            Console.WriteLine("Escribe un numero: ");
            string entrada = Console.ReadLine();

            if (int.TryParse(entrada, out int input))
            {
                if (input == 0)
                {
                    Console.WriteLine("Es un 0");
                }
                else if (input < 0)
                {
                    Console.WriteLine("Es un numero negativo");
                }
                else if (input > 0)
                {
                    Console.WriteLine("Es un numero positivo");
                }
            }
            else
            {
                Console.WriteLine("Numero invalido");
            }
        }
    }
}
