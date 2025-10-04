using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepasoObjetos
{
    public class Producto : IPrecio
    {
        public int Codigo { get; set; }
        public string Nombre { get; set; }
        public int precio { get; set; }

        public float calcularPrecio()
        {
            throw new NotImplementedException();
        }
    }
}
