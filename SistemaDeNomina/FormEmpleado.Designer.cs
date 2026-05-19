namespace SistemaDeNomina
{
    partial class FormEmpleado
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            groupBox1 = new GroupBox();
            txtSeguro = new TextBox();
            txtApellido = new TextBox();
            txtPrimerNombre = new TextBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            label4 = new Label();
            cmbTipos = new ComboBox();
            groupBox2 = new GroupBox();
            txtSalarioBase = new TextBox();
            txtTarifaComision = new TextBox();
            txtVentasBrutas = new TextBox();
            txtHorasTrabajadas = new TextBox();
            txtSuerdoHora = new TextBox();
            txtSalarioSemanal = new TextBox();
            label10 = new Label();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            btnLimpiar = new Button();
            btnGuardar = new Button();
            label11 = new Label();
            txtbuscarSeguro = new TextBox();
            btnBuscar = new Button();
            btnActualizar = new Button();
            btnVolver = new Button();
            label12 = new Label();
            btnGenerar = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.BackColor = SystemColors.ButtonShadow;
            groupBox1.Controls.Add(txtSeguro);
            groupBox1.Controls.Add(txtApellido);
            groupBox1.Controls.Add(txtPrimerNombre);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Font = new Font("Bell MT", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(37, 95);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(292, 123);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Datos Personales";
            // 
            // txtSeguro
            // 
            txtSeguro.Font = new Font("Bell MT", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSeguro.Location = new Point(158, 80);
            txtSeguro.Name = "txtSeguro";
            txtSeguro.Size = new Size(100, 21);
            txtSeguro.TabIndex = 5;
            // 
            // txtApellido
            // 
            txtApellido.Font = new Font("Bell MT", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtApellido.Location = new Point(158, 53);
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(100, 21);
            txtApellido.TabIndex = 4;
            // 
            // txtPrimerNombre
            // 
            txtPrimerNombre.Font = new Font("Bell MT", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPrimerNombre.Location = new Point(158, 26);
            txtPrimerNombre.Name = "txtPrimerNombre";
            txtPrimerNombre.Size = new Size(100, 21);
            txtPrimerNombre.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Bell MT", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(9, 86);
            label3.Name = "label3";
            label3.Size = new Size(130, 15);
            label3.TabIndex = 2;
            label3.Text = "Numero Seguro Social:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Bell MT", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(9, 59);
            label2.Name = "label2";
            label2.Size = new Size(102, 15);
            label2.TabIndex = 1;
            label2.Text = "Apellido Paterno:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Bell MT", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(9, 32);
            label1.Name = "label1";
            label1.Size = new Size(95, 15);
            label1.TabIndex = 0;
            label1.Text = "Primer Nombre:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Bell MT", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(32, 237);
            label4.Name = "label4";
            label4.Size = new Size(144, 19);
            label4.TabIndex = 1;
            label4.Text = "Tipo de Empleado:";
            // 
            // cmbTipos
            // 
            cmbTipos.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipos.Font = new Font("Bell MT", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbTipos.FormattingEnabled = true;
            cmbTipos.Items.AddRange(new object[] { "Empleado Asalariado", "Empleado por Horas", "Empleado por Comisión", "Empleado Asalariado por Comisión" });
            cmbTipos.Location = new Point(195, 233);
            cmbTipos.Name = "cmbTipos";
            cmbTipos.Size = new Size(121, 23);
            cmbTipos.TabIndex = 2;
            cmbTipos.SelectedIndexChanged += cmbTipos_SelectedIndexChanged;
            // 
            // groupBox2
            // 
            groupBox2.BackColor = SystemColors.ButtonShadow;
            groupBox2.Controls.Add(txtSalarioBase);
            groupBox2.Controls.Add(txtTarifaComision);
            groupBox2.Controls.Add(txtVentasBrutas);
            groupBox2.Controls.Add(txtHorasTrabajadas);
            groupBox2.Controls.Add(txtSuerdoHora);
            groupBox2.Controls.Add(txtSalarioSemanal);
            groupBox2.Controls.Add(label10);
            groupBox2.Controls.Add(label9);
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(label5);
            groupBox2.Font = new Font("Bell MT", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox2.Location = new Point(37, 277);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(292, 193);
            groupBox2.TabIndex = 3;
            groupBox2.TabStop = false;
            groupBox2.Text = "Detalles del Contrato";
            // 
            // txtSalarioBase
            // 
            txtSalarioBase.Enabled = false;
            txtSalarioBase.Font = new Font("Bell MT", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSalarioBase.Location = new Point(130, 163);
            txtSalarioBase.Name = "txtSalarioBase";
            txtSalarioBase.Size = new Size(100, 21);
            txtSalarioBase.TabIndex = 11;
            // 
            // txtTarifaComision
            // 
            txtTarifaComision.Enabled = false;
            txtTarifaComision.Font = new Font("Bell MT", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTarifaComision.Location = new Point(130, 136);
            txtTarifaComision.Name = "txtTarifaComision";
            txtTarifaComision.Size = new Size(100, 21);
            txtTarifaComision.TabIndex = 10;
            // 
            // txtVentasBrutas
            // 
            txtVentasBrutas.Enabled = false;
            txtVentasBrutas.Font = new Font("Bell MT", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtVentasBrutas.Location = new Point(130, 109);
            txtVentasBrutas.Name = "txtVentasBrutas";
            txtVentasBrutas.Size = new Size(100, 21);
            txtVentasBrutas.TabIndex = 9;
            // 
            // txtHorasTrabajadas
            // 
            txtHorasTrabajadas.Enabled = false;
            txtHorasTrabajadas.Font = new Font("Bell MT", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtHorasTrabajadas.Location = new Point(130, 82);
            txtHorasTrabajadas.Name = "txtHorasTrabajadas";
            txtHorasTrabajadas.Size = new Size(100, 21);
            txtHorasTrabajadas.TabIndex = 8;
            // 
            // txtSuerdoHora
            // 
            txtSuerdoHora.Enabled = false;
            txtSuerdoHora.Font = new Font("Bell MT", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSuerdoHora.Location = new Point(130, 55);
            txtSuerdoHora.Name = "txtSuerdoHora";
            txtSuerdoHora.Size = new Size(100, 21);
            txtSuerdoHora.TabIndex = 7;
            // 
            // txtSalarioSemanal
            // 
            txtSalarioSemanal.Enabled = false;
            txtSalarioSemanal.Font = new Font("Bell MT", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSalarioSemanal.Location = new Point(130, 28);
            txtSalarioSemanal.Name = "txtSalarioSemanal";
            txtSalarioSemanal.Size = new Size(100, 21);
            txtSalarioSemanal.TabIndex = 6;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Bell MT", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label10.Location = new Point(7, 169);
            label10.Name = "label10";
            label10.Size = new Size(76, 15);
            label10.TabIndex = 5;
            label10.Text = "Salario Base:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Bell MT", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.Location = new Point(7, 142);
            label9.Name = "label9";
            label9.Size = new Size(97, 15);
            label9.TabIndex = 4;
            label9.Text = "Tarifa Comision:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Bell MT", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.Location = new Point(6, 115);
            label8.Name = "label8";
            label8.Size = new Size(80, 15);
            label8.TabIndex = 3;
            label8.Text = "Venta Brutas:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Bell MT", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(6, 88);
            label7.Name = "label7";
            label7.Size = new Size(106, 15);
            label7.TabIndex = 2;
            label7.Text = "Horas Trabajadas:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Bell MT", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(6, 61);
            label6.Name = "label6";
            label6.Size = new Size(98, 15);
            label6.TabIndex = 1;
            label6.Text = "Sueldo por Hora:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Bell MT", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(6, 34);
            label5.Name = "label5";
            label5.Size = new Size(97, 15);
            label5.TabIndex = 0;
            label5.Text = "Salario Semanal:";
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(97, 476);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(92, 43);
            btnLimpiar.TabIndex = 13;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(2, 476);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(92, 43);
            btnGuardar.TabIndex = 12;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Bell MT", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.Location = new Point(12, 49);
            label11.Name = "label11";
            label11.Size = new Size(192, 19);
            label11.TabIndex = 4;
            label11.Text = "Buscar por Seguro Social:";
            // 
            // txtbuscarSeguro
            // 
            txtbuscarSeguro.Font = new Font("Bell MT", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtbuscarSeguro.Location = new Point(206, 47);
            txtbuscarSeguro.Name = "txtbuscarSeguro";
            txtbuscarSeguro.Size = new Size(100, 21);
            txtbuscarSeguro.TabIndex = 5;
            // 
            // btnBuscar
            // 
            btnBuscar.Font = new Font("Bell MT", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnBuscar.Location = new Point(309, 46);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(61, 22);
            btnBuscar.TabIndex = 6;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // btnActualizar
            // 
            btnActualizar.Location = new Point(195, 476);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(92, 43);
            btnActualizar.TabIndex = 14;
            btnActualizar.Text = "Actualizar \r\nCambios";
            btnActualizar.UseVisualStyleBackColor = true;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // btnVolver
            // 
            btnVolver.Font = new Font("Bell MT", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnVolver.Location = new Point(293, 476);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(80, 43);
            btnVolver.TabIndex = 15;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = true;
            btnVolver.Click += btnVolver_Click;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Bell MT", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label12.Location = new Point(17, 13);
            label12.Name = "label12";
            label12.Size = new Size(250, 19);
            label12.TabIndex = 16;
            label12.Text = "Prueba Rendimiento 1k Personas:";
            // 
            // btnGenerar
            // 
            btnGenerar.Font = new Font("Bell MT", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGenerar.Location = new Point(273, 9);
            btnGenerar.Name = "btnGenerar";
            btnGenerar.Size = new Size(75, 23);
            btnGenerar.TabIndex = 17;
            btnGenerar.Text = "Generar\r\n";
            btnGenerar.UseVisualStyleBackColor = true;
            btnGenerar.Click += btnGenerar_Click;
            // 
            // FormEmpleado
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(382, 524);
            Controls.Add(btnGenerar);
            Controls.Add(label12);
            Controls.Add(btnVolver);
            Controls.Add(btnActualizar);
            Controls.Add(btnLimpiar);
            Controls.Add(btnBuscar);
            Controls.Add(btnGuardar);
            Controls.Add(txtbuscarSeguro);
            Controls.Add(label11);
            Controls.Add(groupBox2);
            Controls.Add(cmbTipos);
            Controls.Add(label4);
            Controls.Add(groupBox1);
            Name = "FormEmpleado";
            Text = "Registro y Actualizacion de Empleado";
            Load += Form1_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private TextBox txtSeguro;
        private TextBox txtApellido;
        private TextBox txtPrimerNombre;
        private Label label3;
        private Label label2;
        private Label label1;
        private Label label4;
        private ComboBox cmbTipos;
        private GroupBox groupBox2;
        private Label label10;
        private Label label9;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label5;
        private TextBox txtTarifaComision;
        private TextBox txtVentasBrutas;
        private TextBox txtHorasTrabajadas;
        private TextBox txtSuerdoHora;
        private TextBox txtSalarioSemanal;
        private TextBox txtSalarioBase;
        private Button btnLimpiar;
        private Button btnGuardar;
        private Label label11;
        private TextBox txtbuscarSeguro;
        private Button btnBuscar;
        private Button btnActualizar;
        private Button btnVolver;
        private Label label12;
        private Button btnGenerar;
    }
}
