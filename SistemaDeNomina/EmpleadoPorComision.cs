using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaDeNomina
{
    public class EmpleadoPorComision : Empleado 
    {
      
        public decimal VentasBrutas { get; set; }
        public decimal TarifaComision { get; set; }

        public EmpleadoPorComision(string primerNombre, string apellidoPaterno, string seguroSocial, decimal ventasBrutas, decimal tarifaComision)
          : base(primerNombre, apellidoPaterno, seguroSocial)
        {
            VentasBrutas = ventasBrutas;
            TarifaComision = tarifaComision;

        }

        public EmpleadoPorComision(string primerNombre, string apellidoPaterno, string seguroSocial) : base(primerNombre, apellidoPaterno, seguroSocial)
        {
        }

        public override decimal CalcularPago()
        {
           return VentasBrutas * TarifaComision;
        }
    }
}
