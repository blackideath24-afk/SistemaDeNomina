using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaDeNomina
{
    public class EmpleadoPorHoras : Empleado 
    {
        public decimal SueldoPorHora { get; set; }
        public decimal Horastrabajadas { get; set; }

        public EmpleadoPorHoras(string primerNombre, string apellidoPaterno, string seguroSocial, decimal sueldoPorHora, decimal horastrabajadas): 
            base(primerNombre, apellidoPaterno, seguroSocial)
        {
            SueldoPorHora = sueldoPorHora;
            Horastrabajadas = horastrabajadas;
        }

        public override decimal CalcularPago()
        {
            if (Horastrabajadas <= 40)
            {
                return SueldoPorHora * Horastrabajadas;
            }

            else
            {
                decimal pagoBase = SueldoPorHora * 40;
                decimal horasExtras = Horastrabajadas - 40;
                decimal pagoExtras = Horastrabajadas * (SueldoPorHora * 1.5m);

                return pagoBase + pagoExtras;
            }
            
        }
    }
}
