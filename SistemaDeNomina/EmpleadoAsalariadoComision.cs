using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaDeNomina
{
    internal class EmpleadoAsalariadoComision : EmpleadoPorComision
    {

        public decimal SalarioBase { get; set;  }
       
        public EmpleadoAsalariadoComision(string primerNombre, string apellidoPaterno, string seguroSocial, decimal ventasBrutas, decimal tarifaComision, decimal salarioBase)
            : base(primerNombre, apellidoPaterno, seguroSocial, ventasBrutas, tarifaComision)
        {
            SalarioBase = salarioBase;
        }

        public override decimal CalcularPago()
        {
           decimal pagoPorComision = base.CalcularPago();

           decimal bonoAdicional = SalarioBase * 0.10m;
            return pagoPorComision * SalarioBase + bonoAdicional;
        }
    }
}
