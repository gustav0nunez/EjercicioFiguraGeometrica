using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EjercicioFiguraGeometrica
{
    public class Circulo : FiguraGeometrica
    {
        public float Radio { get; set; }
        public override float CalcularPerimetro()
        {
            return 2 * (float)Math.PI;
        }

        public override float CalcularArea()
        {
            return Radio * Radio * (float)Math.PI;
        }
    }
}
