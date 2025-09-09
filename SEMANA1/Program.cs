using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SEMANA1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ejer4();
            Console.ReadKey(); //detenimiento de consola
        }

        static void ejer1()
        {
            string nombre, carrera;

            Console.Write("Ingrese su nombre: ");
            nombre = Console.ReadLine();

            Console.Write("Ingrese su carrera: ");
            carrera = Console.ReadLine();

            Console.WriteLine($"\n{nombre}, bienvenido al curso " +
                $"de Fundamentos de Algoritmo de la carrera {carrera}");
        }

        static void ejer2()
        {
            Console.WriteLine("\"JUAN\"");
        }

        static void ejer3()
        {
            Console.WriteLine("Ingrese número 1: ");
            int num1 = int.Parse(Console.ReadLine());

            Console.WriteLine("Ingrese número 2: ");
            int num2 = int.Parse(Console.ReadLine());
            double divi = (double)num1 / (double)num2;

            Console.WriteLine("Suma: "+(num1 + num2));
            Console.WriteLine("Resta: "+(num1 - num2));
            Console.WriteLine("Multplicación:" + (num1 * num2));
            Console.WriteLine("División: " + divi);

        }

        static void ejer4()
        {
            Console.WriteLine("INGRESE UN NUMERO DECIMAL: ");
            double num = double.Parse(Console.ReadLine());

            double raiz = Math.Sqrt(num);
            double redo = Math.Round(num, 2);
            double cubo = Math.Pow(num, 3);
            double cubica = Math.Pow(num,1/3d);

            Console.WriteLine("RAIZ CUADRADA: " + raiz);
            Console.WriteLine("REDONDEADO: " + redo);
            Console.WriteLine("ELEVADO A 3: " + cubo);
            Console.WriteLine("RAIZ CUBICA: " + cubica);

        }

        static void ejer5()
        {

        }

        static void ejer6()
        {

        }
    }
}
