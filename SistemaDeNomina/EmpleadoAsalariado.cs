using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaDeNomina
{
    public class EmpleadoAsalariado : Empleado 
    {
        public decimal SalarioSemanal { get; set; }

        public EmpleadoAsalariado(string primerNombre, string apellidoPaterno, string seguroSocial, decimal salarioSemanal) : base(primerNombre, apellidoPaterno, seguroSocial)
        {
            SalarioSemanal = salarioSemanal;
        }

        public override decimal CalcularPago()
        {
            return SalarioSemanal;
        }
    }
}
