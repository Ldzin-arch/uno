using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Generador de ventas");
            Random rnd = new Random();
            string[] dias = { "lunes", "martes", "miercoles", "jueves", "viernes" };
            bool repetir = true;
            while (repetir)
            {
                int[] ventas = new int[5];
                int mayor = 0;
                int diaMayor = 0;
                Console.WriteLine("\n-------Ventas de la semana--------");
            for (int i = 0; i < 5; i++)
                {
                    ventas[i] = rnd.Next(500, 2000);
                    Console.WriteLine("las ventas que se hicieron: " + dias[i] + "" + ventas[i]);
                    if (ventas[i] > mayor)
                    {
                        mayor = ventas[i];
                        diaMayor = i;
                    }
                }
                Console.WriteLine($"\nMonto mayor es de:" + mayor);
                Console.WriteLine($"\nDia de mayor venta: " + diaMayor);
                if (diaMayor == 4)
                {
                    repetir = false;
                    Console.WriteLine("\n Fin: El mayor monto cayo en el día viernes");
                }
                else
                {
                    Console.WriteLine("El mayor monto no cayo en el día viernes, repitiendo...");
                }
            }
        }
    }
}
