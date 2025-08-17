using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class palindromo
    {
        public static void Ejecutar()
        {
            Console.Write("Ingresa un texto: ");
            string input = Console.ReadLine();

            Console.WriteLine(EsPalindromo(input) ? "Es palindromo" : "No es palindromo");
        }
        static bool EsPalindromo(string text)
        {
            if (string.IsNullOrEmpty(text)) return false;

            string normal = new string(text
                .Where(char.IsLetterOrDigit)
                .Select(char.ToLowerInvariant)
                .ToArray()
            );

            var inverso = new string(normal.Reverse().ToArray());
            return inverso == normal;
        }
    }
}
