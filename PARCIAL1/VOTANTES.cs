using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PARCIAL1
{
    
    public class VOTANTES: Persona
    {
        public bool Apto { get; set; }

        public VOTANTES(string nombre, string apellido, string direccion, int dni, int circuito, bool apto)
        : base(nombre, apellido, direccion, dni, circuito)
        {
            Apto = apto;
        }

        // PARA CREAR UN VOTANTE NUEVO
        public VOTANTES(string nombre, string apellido, string direccion, int dni, int circuito)
        : base(nombre, apellido, direccion, dni, circuito)
        {
            Apto = true;
        }

        public override string ObtenerDetalles()
        {
           
            string Estado = Apto ? "No" : "Sí";

            return $"{base.ObtenerDetalles()}, ¿Ya Votó?: {Estado}";
        }
    }
     
}
