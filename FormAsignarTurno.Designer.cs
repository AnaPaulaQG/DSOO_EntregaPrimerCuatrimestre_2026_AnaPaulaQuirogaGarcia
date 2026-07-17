namespace DSOO_EntregaPrimerCuatrimestre_2026
{
    partial class FormAsignarTurno
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            txtMotivo = new TextBox();
            btnRegistrar = new Button();
            cmbMascotas = new ComboBox();
            cmbVeterinarios = new ComboBox();
            dtpFecha = new DateTimePicker();
            cmbHora = new ComboBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 26);
            label1.Name = "label1";
            label1.Size = new Size(96, 15);
            label1.TabIndex = 0;
            label1.Text = "Asignar un turno";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 66);
            label2.Name = "label2";
            label2.Size = new Size(52, 15);
            label2.TabIndex = 1;
            label2.Text = "Mascota";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 95);
            label3.Name = "label3";
            label3.Size = new Size(63, 15);
            label3.TabIndex = 3;
            label3.Text = "Veterinario";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 124);
            label4.Name = "label4";
            label4.Size = new Size(38, 15);
            label4.TabIndex = 5;
            label4.Text = "Fecha";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 153);
            label5.Name = "label5";
            label5.Size = new Size(33, 15);
            label5.TabIndex = 6;
            label5.Text = "Hora";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(12, 182);
            label6.Name = "label6";
            label6.Size = new Size(121, 15);
            label6.TabIndex = 9;
            label6.Text = "Motivo de la consulta";
            // 
            // txtMotivo
            // 
            txtMotivo.Location = new Point(159, 179);
            txtMotivo.Name = "txtMotivo";
            txtMotivo.Size = new Size(121, 23);
            txtMotivo.TabIndex = 10;
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(84, 227);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(93, 23);
            btnRegistrar.TabIndex = 11;
            btnRegistrar.Text = "Registrar turno";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // cmbMascotas
            // 
            cmbMascotas.FormattingEnabled = true;
            cmbMascotas.Location = new Point(159, 58);
            cmbMascotas.Name = "cmbMascotas";
            cmbMascotas.Size = new Size(121, 23);
            cmbMascotas.TabIndex = 12;
            // 
            // cmbVeterinarios
            // 
            cmbVeterinarios.FormattingEnabled = true;
            cmbVeterinarios.Location = new Point(159, 92);
            cmbVeterinarios.Name = "cmbVeterinarios";
            cmbVeterinarios.Size = new Size(121, 23);
            cmbVeterinarios.TabIndex = 13;
            // 
            // dtpFecha
            // 
            dtpFecha.Format = DateTimePickerFormat.Short;
            dtpFecha.Location = new Point(159, 121);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(121, 23);
            dtpFecha.TabIndex = 14;
            // 
            // cmbHora
            // 
            cmbHora.FormattingEnabled = true;
            cmbHora.Location = new Point(159, 153);
            cmbHora.Name = "cmbHora";
            cmbHora.Size = new Size(121, 23);
            cmbHora.TabIndex = 15;
            // 
            // FormAsignarTurno
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(cmbHora);
            Controls.Add(dtpFecha);
            Controls.Add(cmbVeterinarios);
            Controls.Add(cmbMascotas);
            Controls.Add(btnRegistrar);
            Controls.Add(txtMotivo);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FormAsignarTurno";
            Text = "AsignarTurno";
            Load += FormAsignarTurno_Load_1;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox txtMotivo;
        private Button btnRegistrar;
        private ComboBox cmbMascotas;
        private ComboBox cmbVeterinarios;
        private DateTimePicker dtpFecha;
        private ComboBox cmbHora;
    }
}