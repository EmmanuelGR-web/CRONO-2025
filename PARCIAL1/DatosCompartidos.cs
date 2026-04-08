using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PARCIAL1
{
    public static class DatosCompartidos
    {
        public static List<VOTANTES> Padron { get; set; } = new List<VOTANTES>();
        public static HashSet<AUTORIDADES> Autoridades { get; set; } = new HashSet<AUTORIDADES>();
        public static Dictionary<string, int> ResultadosVotacion { get; set; } = new Dictionary<string, int>()
        {
            { "FrenteTucumanPrimero", 0 },
            { "FuerzaRepublicana", 0 },
            { "LaLibertadAvanza", 0 },
            { "FrenteDeIzquierda", 0 },
            { "CREO", 0 },
            { "Voto Nulo",0}
        };
    }
}
