using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaDeNomina
{
    public abstract class Empleado
    {
        public String PrimerNombre { get; set; }
        public String ApellidoPaterno { get;  set; }
        public String SeguroSocial { get; set; }


        public Empleado(String primerNombre, String apellidoPaterno, String seguroSocial)
        {
            PrimerNombre = primerNombre;
            ApellidoPaterno = apellidoPaterno;
            SeguroSocial = seguroSocial;
        }

        public abstract decimal CalcularPago();
    }
}
