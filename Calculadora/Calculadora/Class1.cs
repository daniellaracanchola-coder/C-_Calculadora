using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Operaciones.Modelos
{
    class basics
    {
        public int a { get; set; }
        public int b { get; set; }
        public int decision { get; set; }
        public int Salir { get; set; }
        public int Sumar(int a, int b)
        {
            int result = a + b;
            return result;
        }
        public int Restar(int a, int b)
        {
            int resultadoR = a - b;
            return resultadoR;
        }
        public int Multiplicar(int a, int b)
        {
            int resultadoM = a * b;
            return resultadoM;
        }
        public float Dividir(int a, int b)
        {
            float resultadoD = (float)a / b;
            return resultadoD;
        }
    }
}