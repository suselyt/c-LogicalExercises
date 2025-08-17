using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class ValidarCorreo
    {
        public static void Ejecutar()
        {
            Console.WriteLine("Ingrese un correo: ");
            string correo = Console.ReadLine()?.Trim();

            if (string.IsNullOrEmpty(correo)) return;
            if (correo.Contains("@") && correo.Contains("."))
            {
                Console.WriteLine("El correo es valido");
            }
            else
            {
                Console.WriteLine("El correo ingresado es invalido");
            }
        }
    }
}
