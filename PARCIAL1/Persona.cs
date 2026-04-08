using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PARCIAL1
{
    public class Persona
    {
     
            public string Nombre { get; set; }
            public string Apellido { get; set; }
            public string Direccion { get; set; }
            public int Dni { get; set; }
            public int Circuito { get; set; }

            public Persona(string name, string surname, string adress, int dni, int cir)
            {
                Nombre = name;
                Apellido = surname;
                Direccion = adress;
                Dni = dni;
                Circuito = cir;
            }

        public virtual string ObtenerDetalles()
        {
            return $"Nombre: {Nombre}, Apellido: {Apellido}, DNI: {Dni}, Dirección: {Direccion}";
        }
    }
}
