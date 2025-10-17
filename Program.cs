using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Biblioteca_clase;

namespace PROYECTO1
{
    internal class Program
    {

        static void Main(string[] args)
        {
            Calculadora c = new Calculadora();//siempre para publico
            Console.WriteLine("Ingrese N1°:");
            int numero1 = int.Parse((Console.ReadLine()));
            Console.WriteLine("Ingrese N2°:");
            int numero2 = int.Parse((Console.ReadLine()));
            int resultado = 0;
            c.suma(numero1,numero2);
            c.resta(numero1,numero2);
            c.multiplicar(numero1,numero2,resultado);//referencia
            Console.WriteLine("La multiplicacion es:" + resultado);
            c.division(numero1, numero2, resultado);//out
        }
    }
}
