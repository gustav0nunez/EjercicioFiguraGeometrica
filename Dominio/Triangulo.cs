using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EjercicioFiguraGeometrica
{
    public class Triangulo : FiguraGeometrica

    {

        public float Base { get; set; }
        public float Altura { get; set; }
        public override float CalcularArea()
        {
            return (Base * Altura)/2;
        }

        public override float CalcularPerimetro()
        {
            
            return Base * Altura * 2;
        }
    }
}
