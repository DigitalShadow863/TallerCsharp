using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TallerCsharp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Escribir mensaje
            Console.WriteLine("Bienvenido a C#");

            //-- definir variables --
            int a, b, c;
            //--entrada datos --
            Console.WriteLine("ingrese primer numero");
            //guardas valor de la consola
            a= int.Parse(Console.ReadLine());
            //a= int.TryParse(Console.readline()); //boolean true o false

            Console.WriteLine("ingrese primer numero");
            //guardas valor de la consola
            b = Convert.ToInt32(Console.ReadLine());
            //b= int.TryParse(Console.readline()); //boolean true o false

            //--proceso--
            c = a * b;

            //salida de datos
            Console.WriteLine("el producto es: " + c);
            Console.WriteLine($"el producto de {a} * {b} = {c}");






            //Detener pantalla para mostrar resultado
            Console.ReadKey();

        }
    }
}
