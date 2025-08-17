using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class numeroPar
    {
        public static void Ejecutar()
        {
            for (int i = 1; i <= 100; i++)
            {
                if(i % 2 == 0)
                {
                    Console.WriteLine(i);

                }
            }
        }
    }
}
