
namespace SistemaDeNomina
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnRegistral_Click(object sender, EventArgs e)
        {
            FormEmpleado ventanaEmpleado = new FormEmpleado();
            ventanaEmpleado.Show();
            this.Hide();
        }

        private void btnProcesar_Click(object sender, EventArgs e)
        {
            FormReportes ventanaReportes = new FormReportes();
            ventanaReportes.Show();
            this.Hide();
        }
    }
}
