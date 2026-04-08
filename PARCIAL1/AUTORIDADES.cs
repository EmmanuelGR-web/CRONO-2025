using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PARCIAL1
{
   
    public class AUTORIDADES : Persona
    {
        public string Cargo { get; set; }
        public string Clave { get; set; }

        public AUTORIDADES(string nombre, string apellido, string direccion, int dni, int circuito, bool apto, string cargo, string clave)
            : base(nombre, apellido, direccion, dni, circuito)
        {
            Cargo = cargo;
            Clave = clave;
        }

        public override string ObtenerDetalles()
        {
            return $"{base.ObtenerDetalles()}, Cargo: {Cargo}";
        }

    }
}
