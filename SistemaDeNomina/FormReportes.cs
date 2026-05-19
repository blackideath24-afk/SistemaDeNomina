
namespace SistemaDeNomina
{
    public partial class FormReportes : Form
    {
        public FormReportes()
        {
            InitializeComponent();
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            Form1 menuPrincipal = new Form1();
            menuPrincipal.Show();

            this.Close();
        }

        private void btnProcesarNomina_Click(object sender, EventArgs e)
        {
           dgvNomina.Rows.Clear();
    decimal totalGeneral = 0m;

    if (FormEmpleado.listaEmpleados.Count == 0)
    {
        MessageBox.Show("No hay empleados registrados en el sistema todavia.", "Tabla Vacia", MessageBoxButtons.OK, MessageBoxIcon.Information);
        return;
    }

    foreach (Empleado emp in FormEmpleado.listaEmpleados)
    {
        string nombreCompleto = emp.PrimerNombre + " " + emp.ApellidoPaterno;
        string seguro = emp.SeguroSocial;
        string tipoEmpleado = "";
        string detalleCalculo = "";

        decimal pagoSemanal = emp.CalcularPago(); 

        if (emp is EmpleadoAsalariadoComision empAsalCom)
        {
            tipoEmpleado = "Asalariado por Comisiin";
            detalleCalculo = $"Base + ({empAsalCom.VentasBrutas} * {empAsalCom.TarifaComision})";
        }
        else if (emp is EmpleadoAsalariado empAsal)
        {
            tipoEmpleado = "Asalariado";
            detalleCalculo = "Salario Fijo Semanal";
        }
        else if (emp is EmpleadoPorHoras empHoras)
        {
            tipoEmpleado = "Por Horas";
                    detalleCalculo = $"{empHoras.Horastrabajadas} hrs x {empHoras.SueldoPorHora}";
                }
        else if (emp is EmpleadoPorComision empCom)
        {
            tipoEmpleado = "Por Comision";
            detalleCalculo = $"{empCom.VentasBrutas} * {empCom.TarifaComision}";
        }

        dgvNomina.Rows.Add(nombreCompleto, seguro, tipoEmpleado, detalleCalculo, pagoSemanal.ToString("C2"));

        totalGeneral += pagoSemanal;
    }

    lblTotalNomina.Text = totalGeneral.ToString("C2");
}
    }
}
