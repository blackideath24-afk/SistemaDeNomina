namespace SistemaDeNomina
{
    partial class Form1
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
            btnRegistral = new Button();
            btnProcesar = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.BackColor = Color.MidnightBlue;
            label1.Font = new Font("Bell MT", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(40, 9);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(648, 94);
            label1.TabIndex = 0;
            label1.Text = "SISTEMA DE NOMINA";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnRegistral
            // 
            btnRegistral.BackColor = Color.RoyalBlue;
            btnRegistral.FlatStyle = FlatStyle.Flat;
            btnRegistral.Font = new Font("Bell MT", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegistral.ForeColor = SystemColors.ButtonHighlight;
            btnRegistral.Location = new Point(69, 181);
            btnRegistral.Name = "btnRegistral";
            btnRegistral.Size = new Size(227, 106);
            btnRegistral.TabIndex = 1;
            btnRegistral.Text = "Gestion de Empleados \r\n(Registral y Actualizar)";
            btnRegistral.UseVisualStyleBackColor = false;
            btnRegistral.Click += btnRegistral_Click;
            // 
            // btnProcesar
            // 
            btnProcesar.BackColor = Color.DarkOrange;
            btnProcesar.FlatStyle = FlatStyle.Flat;
            btnProcesar.Font = new Font("Bell MT", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnProcesar.ForeColor = SystemColors.ButtonHighlight;
            btnProcesar.Location = new Point(431, 181);
            btnProcesar.Name = "btnProcesar";
            btnProcesar.Size = new Size(227, 106);
            btnProcesar.TabIndex = 2;
            btnProcesar.Text = "Procesar Nomina y Reportes";
            btnProcesar.UseVisualStyleBackColor = false;
            btnProcesar.Click += btnProcesar_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(736, 420);
            Controls.Add(btnProcesar);
            Controls.Add(btnRegistral);
            Controls.Add(label1);
            Font = new Font("Bell MT", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private Label label1;
        private Button btnRegistral;
        private Button btnProcesar;
    }
}
