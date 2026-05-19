
namespace SistemaDeNomina
{
    public partial class FormEmpleado : Form
    {
        public static List<Empleado> listaEmpleados = new List<Empleado>();
        public FormEmpleado()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {

            try
            {
                string seguroSocial = txtSeguro.Text;

                string nombre = txtPrimerNombre.Text;
                string apellido = txtApellido.Text;

                if (string.IsNullOrEmpty(seguroSocial) || string.IsNullOrEmpty(nombre) || string.IsNullOrEmpty(apellido))
                {
                    MessageBox.Show("Por favor, llene los datos personales basicos.", "Campos Vacios", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }


                Empleado nuevoEmpleado = null;
                string tipo = cmbTipos.SelectedItem.ToString().ToLower();

                if (tipo.Contains("asalariado") && tipo.Contains("comi"))
                {
                    nuevoEmpleado = new EmpleadoAsalariadoComision(nombre, apellido, seguroSocial,
                        decimal.Parse(txtVentasBrutas.Text), decimal.Parse(txtTarifaComision.Text), decimal.Parse(txtSalarioBase.Text));
                }
                else if (tipo.Contains("asalariado"))
                {
                    nuevoEmpleado = new EmpleadoAsalariado(nombre, apellido, seguroSocial, decimal.Parse(txtSalarioSemanal.Text));
                }
                else if (tipo.Contains("horas"))
                {
                    nuevoEmpleado = new EmpleadoPorHoras(nombre, apellido, seguroSocial,
                        decimal.Parse(txtSuerdoHora.Text), decimal.Parse(txtHorasTrabajadas.Text));
                }
                else if (tipo.Contains("comi"))
                {
                    nuevoEmpleado = new EmpleadoPorComision(nombre, apellido, seguroSocial,
                        decimal.Parse(txtVentasBrutas.Text), decimal.Parse(txtTarifaComision.Text));
                }

                if (nuevoEmpleado != null)
                {
                    listaEmpleados.Add(nuevoEmpleado);
                    MessageBox.Show("¡Empleado registrado con éxito en el sistema!", "Guardado Correcto", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    cmbTipos.SelectedIndex = -1;
                    txtPrimerNombre.Clear();
                    txtApellido.Clear();
                    txtbuscarSeguro.Clear();
                    txtSeguro.Clear();
                    txtSalarioSemanal.Clear();
                    txtSuerdoHora.Clear();
                    txtHorasTrabajadas.Clear();
                    txtVentasBrutas.Clear();
                    txtTarifaComision.Clear();
                    txtSalarioBase.Clear();
                    txtPrimerNombre.Focus();

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: Verifique que completo todos los campos numéricos del contrato utilizando la coma (,) para los decimales.", "Error de Formato", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtPrimerNombre.Clear();
            txtApellido.Clear();
            txtbuscarSeguro.Clear();
            txtSeguro.Clear();

            cmbTipos.SelectedIndex = -1;

            txtSalarioSemanal.Clear();
            txtSuerdoHora.Clear();
            txtHorasTrabajadas.Clear();
            txtVentasBrutas.Clear();
            txtTarifaComision.Clear();
            txtSalarioBase.Clear();
            txtPrimerNombre.Focus();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string ssBuscado = txtbuscarSeguro.Text;
            bool empleadoEncontrado = false;

            foreach (Empleado emp in listaEmpleados)
            {
                if (emp.SeguroSocial == ssBuscado)
                {
                    empleadoEncontrado = true;

                    txtPrimerNombre.Text = emp.PrimerNombre;
                    txtApellido.Text = emp.ApellidoPaterno;

                    if (emp is EmpleadoAsalariado)
                    {
                        cmbTipos.SelectedItem = "Empleado Asalariado";
                        EmpleadoAsalariado empAsalariado = (EmpleadoAsalariado)emp;
                        txtSalarioSemanal.Text = empAsalariado.SalarioSemanal.ToString();
                    }
                    else if (emp is EmpleadoPorHoras)
                    {
                        cmbTipos.SelectedItem = "Empleado por Horas";
                        EmpleadoPorHoras empHoras = (EmpleadoPorHoras)emp;
                        txtSuerdoHora.Text = empHoras.SueldoPorHora.ToString();
                        txtHorasTrabajadas.Text = empHoras.Horastrabajadas.ToString();
                    }
                    else if (emp is EmpleadoAsalariadoComision)
                    {
                        cmbTipos.SelectedItem = "Empleado Asalariado por Comision";
                        EmpleadoAsalariadoComision empAsalCom = (EmpleadoAsalariadoComision)emp;
                        txtVentasBrutas.Text = empAsalCom.VentasBrutas.ToString();
                        txtTarifaComision.Text = empAsalCom.TarifaComision.ToString();
                        txtSalarioBase.Text = empAsalCom.SalarioBase.ToString();
                    }
                    else if (emp is EmpleadoPorComision)
                    {
                        cmbTipos.SelectedItem = "Empleado por Comision";
                        EmpleadoPorComision empCom = (EmpleadoPorComision)emp;
                        txtVentasBrutas.Text = empCom.VentasBrutas.ToString();
                        txtTarifaComision.Text = empCom.TarifaComision.ToString();
                    }

                    MessageBox.Show("Empleado encontrado y datos cargados.", "Busqueda Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    break;
                }
            }

            if (empleadoEncontrado == false)
            {
                MessageBox.Show("No se encontro ningun empleado con ese Seguro Social.", "No encontrado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            try
            {
                string ssBuscado = txtbuscarSeguro.Text;
                bool empleadoActualizado = false;

                foreach (Empleado emp in listaEmpleados)
                {
                    if (emp.SeguroSocial == ssBuscado)
                    {
                        emp.PrimerNombre = txtPrimerNombre.Text;
                        emp.ApellidoPaterno = txtApellido.Text;

                        if (emp is EmpleadoAsalariado)
                        {
                            EmpleadoAsalariado empAsalariado = (EmpleadoAsalariado)emp;
                            empAsalariado.SalarioSemanal = decimal.Parse(txtSalarioSemanal.Text);
                        }
                        else if (emp is EmpleadoPorHoras)
                        {
                            EmpleadoPorHoras empHoras = (EmpleadoPorHoras)emp;
                            empHoras.SueldoPorHora = decimal.Parse(txtSuerdoHora.Text);
                            empHoras.Horastrabajadas = decimal.Parse(txtHorasTrabajadas.Text);
                        }
                        else if (emp is EmpleadoAsalariadoComision)
                        {
                            EmpleadoAsalariadoComision empAsalCom = (EmpleadoAsalariadoComision)emp;
                            empAsalCom.VentasBrutas = decimal.Parse(txtVentasBrutas.Text);
                            empAsalCom.TarifaComision = decimal.Parse(txtTarifaComision.Text);
                            empAsalCom.SalarioBase = decimal.Parse(txtSalarioBase.Text);
                        }
                        else if (emp is EmpleadoPorComision)
                        {
                            EmpleadoPorComision empCom = (EmpleadoPorComision)emp;
                            empCom.VentasBrutas = decimal.Parse(txtVentasBrutas.Text);
                            empCom.TarifaComision = decimal.Parse(txtTarifaComision.Text);
                        }

                        MessageBox.Show("Datos del empleado actualizados exitosamente.", "Actualización Correcta", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        empleadoActualizado = true;
                        break;
                    }
                }

                if (empleadoActualizado == false)
                {
                    MessageBox.Show("Primero busque un empleado valido para poder actualizar sus datos.", "Atencion", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Asegurate de que los campos numericos esten llenos y estes usando la coma (,) para los decimales.", "Error de captura", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            Form1 menuPrincipal = new Form1();
            menuPrincipal.Show();

            this.Close();
        }


        private void cmbTipos_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbTipos.SelectedItem == null) return;

            txtSalarioSemanal.Enabled = false;
            txtSuerdoHora.Enabled = false;
            txtHorasTrabajadas.Enabled = false;
            txtVentasBrutas.Enabled = false;
            txtTarifaComision.Enabled = false;
            txtSalarioBase.Enabled = false;

            txtSalarioSemanal.Clear();
            txtSuerdoHora.Clear();
            txtHorasTrabajadas.Clear();
            txtVentasBrutas.Clear();
            txtTarifaComision.Clear();
            txtSalarioBase.Clear();

            string tipo = cmbTipos.SelectedItem.ToString().ToLower();

            if (tipo.Contains("asalariado") && tipo.Contains("comi"))
            {
                txtVentasBrutas.Enabled = true;
                txtTarifaComision.Enabled = true;
                txtSalarioBase.Enabled = true;
            }
            else if (tipo.Contains("asalariado"))
            {
                txtSalarioSemanal.Enabled = true;
            }
            else if (tipo.Contains("horas"))
            {
                txtSuerdoHora.Enabled = true;
                txtHorasTrabajadas.Enabled = true;
            }
            else if (tipo.Contains("comi"))
            {
                txtVentasBrutas.Enabled = true;
                txtTarifaComision.Enabled = true;
            }
        }

        private void btnGenerar_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Stopwatch cronometro = new System.Diagnostics.Stopwatch();
            cronometro.Start();

            for (int i = 1; i <= 1000; i++)
            {
                string nombre = "Empleado";
                string apellido = "Prueba " + i;
                string seguro = "SS-" + i;

                Empleado empleadoPrueba = new EmpleadoAsalariado(nombre, apellido, seguro, 25000m);

                FormEmpleado.listaEmpleados.Add(empleadoPrueba);
            }

            cronometro.Stop();
            MessageBox.Show($"¡Prueba Superada!\nSe generaron y guardaron 1000 empleados en la memoria.\n\nTiempo de procesamiento: {cronometro.ElapsedMilliseconds} milisegundos.", "Rendimiento del Sistema", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
