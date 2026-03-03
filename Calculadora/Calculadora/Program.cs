using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Operaciones.Modelos;


namespace Operaciones
{
    class Program
    {
        static void Main(string[] args)
        {
            Modelos.basics Operacion = new Modelos.basics();
            do
            {
                Console.WriteLine("Dame el primer numero");
                Operacion.a = Int32.Parse(Console.ReadLine());
                Console.WriteLine("Dame el segundo numero");
                Operacion.b = Int32.Parse(Console.ReadLine());
                Console.WriteLine("¿Qué operación quiere realizar? Ingrese 1 para suma, 2 para resta, 3 para multiplicación, 4 para división, cualquier otro para salir");
                Operacion.decision = Int32.Parse(Console.ReadLine());
                switch (Operacion.decision)
                {
                    case 1:
                        int resultadoS = Operacion.Sumar(Operacion.a, Operacion.b);
                        Console.WriteLine("El resultado es:" + resultadoS);
                        break;
                    case 2:
                        int resultadoR = Operacion.Restar(Operacion.a, Operacion.b);
                        Console.WriteLine("El resultado es:" + resultadoR);
                        break;
                    case 3:
                        int resultadoM = Operacion.Multiplicar(Operacion.a, Operacion.b);
                        Console.WriteLine("El resultado es:" + resultadoM);
                        break;
                    case 4:
                        float resultadoD = Operacion.Dividir(Operacion.a, Operacion.b);
                        Console.WriteLine("El resultado es:" + resultadoD);
                        break;
                    default:
                        Console.WriteLine("Adios");
                        break;
                }
                Console.WriteLine("¿Quiere hacer otra operacion? Presione 1 para continuar, cualquier otro para salir");
                Operacion.Salir = Int32.Parse(Console.ReadLine());
            } while (Operacion.Salir == 1);
            Console.WriteLine("Adios");
            Console.ReadKey();
        }
    }
}