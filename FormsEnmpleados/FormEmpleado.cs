using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace FormsEnmpleados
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
            cmbTipoEmpleado = new Label();
            comboBox1 = new ComboBox();
            groupBox2 = new GroupBox();
            btnLimpiar = new Button();
            btnGuadar = new Button();
            textBox6 = new TextBox();
            textBox5 = new TextBox();
            textBox4 = new TextBox();
            textBox3 = new TextBox();
            textBox2 = new TextBox();
            textBox1 = new TextBox();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.BackColor = SystemColors.ButtonFace;
            groupBox1.Controls.Add(txtSeguro);
            groupBox1.Controls.Add(txtApellido);
            groupBox1.Controls.Add(txtPrimerNombre);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Font = new Font("Bell MT", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(39, 26);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(259, 141);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Datos Personales";
            // 
            // txtSeguro
            // 
            txtSeguro.Font = new Font("Bell MT", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSeguro.Location = new Point(143, 103);
            txtSeguro.Name = "txtSeguro";
            txtSeguro.Size = new Size(100, 21);
            txtSeguro.TabIndex = 5;
            // 
            // txtApellido
            // 
            txtApellido.Font = new Font("Bell MT", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtApellido.Location = new Point(143, 68);
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(100, 21);
            txtApellido.TabIndex = 4;
            // 
            // txtPrimerNombre
            // 
            txtPrimerNombre.Font = new Font("Bell MT", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPrimerNombre.Location = new Point(143, 36);
            txtPrimerNombre.Name = "txtPrimerNombre";
            txtPrimerNombre.Size = new Size(100, 21);
            txtPrimerNombre.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Bell MT", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(6, 108);
            label3.Name = "label3";
            label3.Size = new Size(130, 15);
            label3.TabIndex = 2;
            label3.Text = "Numero Seguro Social:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Bell MT", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(6, 73);
            label2.Name = "label2";
            label2.Size = new Size(102, 15);
            label2.TabIndex = 1;
            label2.Text = "Apellido Paterno:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Bell MT", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(6, 41);
            label1.Name = "label1";
            label1.Size = new Size(95, 15);
            label1.TabIndex = 0;
            label1.Text = "Primer Nombre:";
            // 
            // cmbTipoEmpleado
            // 
            cmbTipoEmpleado.AutoSize = true;
            cmbTipoEmpleado.Font = new Font("Bell MT", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cmbTipoEmpleado.Location = new Point(27, 203);
            cmbTipoEmpleado.Name = "cmbTipoEmpleado";
            cmbTipoEmpleado.Size = new Size(144, 19);
            cmbTipoEmpleado.TabIndex = 1;
            cmbTipoEmpleado.Text = "Tipo de Empleado:";
            // 
            // comboBox1
            // 
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Empleado Asalariado", "Empleado por Horas", "Empleado por Comisión", "Empleado Asalariado por Comisión" });
            comboBox1.Location = new Point(177, 202);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(121, 23);
            comboBox1.TabIndex = 2;
            // 
            // groupBox2
            // 
            groupBox2.BackColor = SystemColors.ButtonFace;
            groupBox2.Controls.Add(btnLimpiar);
            groupBox2.Controls.Add(btnGuadar);
            groupBox2.Controls.Add(textBox6);
            groupBox2.Controls.Add(textBox5);
            groupBox2.Controls.Add(textBox4);
            groupBox2.Controls.Add(textBox3);
            groupBox2.Controls.Add(textBox2);
            groupBox2.Controls.Add(textBox1);
            groupBox2.Controls.Add(label9);
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(label4);
            groupBox2.Font = new Font("Bell MT", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox2.Location = new Point(37, 252);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(261, 280);
            groupBox2.TabIndex = 3;
            groupBox2.TabStop = false;
            groupBox2.Text = "Detalles del Contrato";
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(140, 247);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(75, 23);
            btnLimpiar.TabIndex = 13;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            // 
            // btnGuadar
            // 
            btnGuadar.Font = new Font("Bell MT", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGuadar.Location = new Point(21, 248);
            btnGuadar.Name = "btnGuadar";
            btnGuadar.Size = new Size(82, 22);
            btnGuadar.TabIndex = 12;
            btnGuadar.Text = "Guardar ";
            btnGuadar.UseVisualStyleBackColor = true;
            // 
            // textBox6
            // 
            textBox6.Location = new Point(129, 196);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(101, 26);
            textBox6.TabIndex = 11;
            // 
            // textBox5
            // 
            textBox5.Location = new Point(129, 158);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(101, 26);
            textBox5.TabIndex = 10;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(129, 124);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(101, 26);
            textBox4.TabIndex = 9;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(129, 91);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(101, 26);
            textBox3.TabIndex = 8;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(129, 57);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(101, 26);
            textBox2.TabIndex = 7;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(129, 23);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(101, 26);
            textBox1.TabIndex = 6;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Bell MT", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.Location = new Point(15, 201);
            label9.Name = "label9";
            label9.Size = new Size(76, 15);
            label9.TabIndex = 5;
            label9.Text = "Salario Base:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Bell MT", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.Location = new Point(6, 163);
            label8.Name = "label8";
            label8.Size = new Size(97, 15);
            label8.TabIndex = 4;
            label8.Text = "Tarifa Comision:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Bell MT", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(6, 129);
            label7.Name = "label7";
            label7.Size = new Size(85, 15);
            label7.TabIndex = 3;
            label7.Text = "Ventas Brutas:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Bell MT", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(6, 96);
            label6.Name = "label6";
            label6.Size = new Size(106, 15);
            label6.TabIndex = 2;
            label6.Text = "Horas Trabajadas:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Bell MT", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(4, 62);
            label5.Name = "label5";
            label5.Size = new Size(104, 15);
            label5.TabIndex = 1;
            label5.Text = "Salarrio por Hora:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Bell MT", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(6, 28);
            label4.Name = "label4";
            label4.Size = new Size(97, 15);
            label4.TabIndex = 0;
            label4.Text = "Salario Semanal:";
            // 
            // FormEmpleado
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(339, 544);
            Controls.Add(groupBox2);
            Controls.Add(comboBox1);
            Controls.Add(cmbTipoEmpleado);
            Controls.Add(groupBox1);
            Font = new Font("Bell MT", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Name = "FormEmpleado";
            Text = "Registro y Actualizacion  de Emplados";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private Label label3;
        private Label label2;
        private Label label1;
        private TextBox txtSeguro;
        private TextBox txtApellido;
        private TextBox txtPrimerNombre;
        private Label cmbTipoEmpleado;
        private ComboBox comboBox1;
        private GroupBox groupBox2;
        private TextBox textBox1;
        private Label label9;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private TextBox textBox3;
        private TextBox textBox2;
        private TextBox textBox4;
        private TextBox textBox6;
        private TextBox textBox5;
        private Button btnLimpiar;
        private Button btnGuadar;
    }
}