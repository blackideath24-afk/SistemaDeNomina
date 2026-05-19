namespace SistemaDeNomina
{
    partial class FormReportes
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
            label1 = new Label();
            label2 = new Label();
            dgvNomina = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            Column5 = new DataGridViewTextBoxColumn();
            btnProcesarNomina = new Button();
            btnVolver = new Button();
            label3 = new Label();
            lblTotalNomina = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvNomina).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Bell MT", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(17, 11);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(412, 37);
            label1.TabIndex = 0;
            label1.Text = "Reporte de Nomina Semanal";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Bell MT", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(44, 64);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(268, 24);
            label2.TabIndex = 2;
            label2.Text = "Nomina Semanal de Empleados";
            // 
            // dgvNomina
            // 
            dgvNomina.AllowUserToAddRows = false;
            dgvNomina.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvNomina.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvNomina.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3, Column4, Column5 });
            dgvNomina.Location = new Point(44, 147);
            dgvNomina.Margin = new Padding(4);
            dgvNomina.Name = "dgvNomina";
            dgvNomina.ReadOnly = true;
            dgvNomina.Size = new Size(957, 326);
            dgvNomina.TabIndex = 3;
            // 
            // Column1
            // 
            Column1.HeaderText = "Nombre Completo";
            Column1.Name = "Column1";
            Column1.ReadOnly = true;
            // 
            // Column2
            // 
            Column2.HeaderText = "Seguro Social";
            Column2.Name = "Column2";
            Column2.ReadOnly = true;
            // 
            // Column3
            // 
            Column3.HeaderText = "Tipo de Empleado";
            Column3.Name = "Column3";
            Column3.ReadOnly = true;
            // 
            // Column4
            // 
            Column4.HeaderText = "Calculo Total ";
            Column4.Name = "Column4";
            Column4.ReadOnly = true;
            // 
            // Column5
            // 
            Column5.HeaderText = "Pago Semanal Total";
            Column5.Name = "Column5";
            Column5.ReadOnly = true;
            // 
            // btnProcesarNomina
            // 
            btnProcesarNomina.Font = new Font("Bell MT", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnProcesarNomina.Location = new Point(690, 91);
            btnProcesarNomina.Margin = new Padding(4);
            btnProcesarNomina.Name = "btnProcesarNomina";
            btnProcesarNomina.Size = new Size(296, 48);
            btnProcesarNomina.TabIndex = 4;
            btnProcesarNomina.Text = "Calcular Nomina Semanal\r\n";
            btnProcesarNomina.UseVisualStyleBackColor = true;
            btnProcesarNomina.Click += btnProcesarNomina_Click;
            // 
            // btnVolver
            // 
            btnVolver.Font = new Font("Bell MT", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnVolver.Location = new Point(690, 491);
            btnVolver.Margin = new Padding(4);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(296, 43);
            btnVolver.TabIndex = 5;
            btnVolver.Text = "Volver al Menu";
            btnVolver.UseVisualStyleBackColor = true;
            btnVolver.Click += btnVolver_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(44, 491);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(191, 19);
            label3.TabIndex = 6;
            label3.Text = "Total a Pagar en Nomina:";
            // 
            // lblTotalNomina
            // 
            lblTotalNomina.AutoSize = true;
            lblTotalNomina.Font = new Font("Bell MT", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotalNomina.Location = new Point(242, 491);
            lblTotalNomina.Name = "lblTotalNomina";
            lblTotalNomina.Size = new Size(44, 18);
            lblTotalNomina.TabIndex = 7;
            lblTotalNomina.Text = "$0.00";
            // 
            // FormReportes
            // 
            AutoScaleDimensions = new SizeF(10F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1059, 570);
            Controls.Add(lblTotalNomina);
            Controls.Add(label3);
            Controls.Add(btnVolver);
            Controls.Add(btnProcesarNomina);
            Controls.Add(dgvNomina);
            Controls.Add(label2);
            Controls.Add(label1);
            Font = new Font("Bell MT", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "FormReportes";
            Text = "-";
            ((System.ComponentModel.ISupportInitialize)dgvNomina).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private DataGridView dgvNomina;
        private Button btnProcesarNomina;
        private Button btnVolver;
        private Label label3;
        private Label lblTotalNomina;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column5;
    }
}
