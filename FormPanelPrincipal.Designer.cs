namespace DSOO_EntregaPrimerCuatrimestre_2026
{
    partial class FormPanelPrincipal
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
            btnTodos1 = new Button();
            btnDr1 = new Button();
            btnDr2 = new Button();
            btnDr3 = new Button();
            DGVFiltro = new DataGridView();
            label2 = new Label();
            btnIrRegistrarMascota = new Button();
            btnIrAsignarTurno = new Button();
            btnIrModificarTurnos = new Button();
            btnIrGestionUsuarios = new Button();
            ((System.ComponentModel.ISupportInitialize)DGVFiltro).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 31);
            label1.Name = "label1";
            label1.Size = new Size(117, 15);
            label1.TabIndex = 0;
            label1.Text = "Filtrar por veterinario";
            // 
            // btnTodos1
            // 
            btnTodos1.Location = new Point(12, 70);
            btnTodos1.Name = "btnTodos1";
            btnTodos1.Size = new Size(79, 23);
            btnTodos1.TabIndex = 1;
            btnTodos1.Text = "Todos";
            btnTodos1.UseVisualStyleBackColor = true;
            btnTodos1.Click += btnTodos1_Click;
            // 
            // btnDr1
            // 
            btnDr1.Location = new Point(12, 99);
            btnDr1.Name = "btnDr1";
            btnDr1.Size = new Size(79, 23);
            btnDr1.TabIndex = 2;
            btnDr1.Text = "Dr.Ibañez";
            btnDr1.UseVisualStyleBackColor = true;
            btnDr1.Click += btnDr1_Click;
            // 
            // btnDr2
            // 
            btnDr2.Location = new Point(12, 128);
            btnDr2.Name = "btnDr2";
            btnDr2.Size = new Size(79, 23);
            btnDr2.TabIndex = 3;
            btnDr2.Text = "Dra.Garcia";
            btnDr2.UseVisualStyleBackColor = true;
            btnDr2.Click += btnDr2_Click;
            // 
            // btnDr3
            // 
            btnDr3.Location = new Point(12, 157);
            btnDr3.Name = "btnDr3";
            btnDr3.Size = new Size(79, 23);
            btnDr3.TabIndex = 4;
            btnDr3.Text = "Dra.Romero";
            btnDr3.UseVisualStyleBackColor = true;
            btnDr3.Click += btnDr3_Click;
            // 
            // DGVFiltro
            // 
            DGVFiltro.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DGVFiltro.Location = new Point(12, 209);
            DGVFiltro.Name = "DGVFiltro";
            DGVFiltro.Size = new Size(776, 148);
            DGVFiltro.TabIndex = 5;
            // 
            // label2
            // 
            label2.AllowDrop = true;
            label2.AutoSize = true;
            label2.Location = new Point(187, 31);
            label2.Name = "label2";
            label2.Size = new Size(193, 15);
            label2.TabIndex = 6;
            label2.Text = "Navegacion hacia otras direcciones";
            // 
            // btnIrRegistrarMascota
            // 
            btnIrRegistrarMascota.Location = new Point(187, 70);
            btnIrRegistrarMascota.Name = "btnIrRegistrarMascota";
            btnIrRegistrarMascota.Size = new Size(119, 23);
            btnIrRegistrarMascota.TabIndex = 7;
            btnIrRegistrarMascota.Text = "Registrar Mascota";
            btnIrRegistrarMascota.UseVisualStyleBackColor = true;
            btnIrRegistrarMascota.Click += btnIrRegistrarMascota_Click;
            // 
            // btnIrAsignarTurno
            // 
            btnIrAsignarTurno.Location = new Point(187, 99);
            btnIrAsignarTurno.Name = "btnIrAsignarTurno";
            btnIrAsignarTurno.Size = new Size(119, 23);
            btnIrAsignarTurno.TabIndex = 8;
            btnIrAsignarTurno.Text = "Asignar Turno";
            btnIrAsignarTurno.UseVisualStyleBackColor = true;
            btnIrAsignarTurno.Click += btnIrAsignarTurno_Click;
            // 
            // btnIrModificarTurnos
            // 
            btnIrModificarTurnos.Location = new Point(187, 128);
            btnIrModificarTurnos.Name = "btnIrModificarTurnos";
            btnIrModificarTurnos.Size = new Size(119, 23);
            btnIrModificarTurnos.TabIndex = 9;
            btnIrModificarTurnos.Text = "Modificar turnos";
            btnIrModificarTurnos.UseVisualStyleBackColor = true;
            btnIrModificarTurnos.Click += btnIrModificarTurnos_Click;
            // 
            // btnIrGestionUsuarios
            // 
            btnIrGestionUsuarios.Location = new Point(187, 157);
            btnIrGestionUsuarios.Name = "btnIrGestionUsuarios";
            btnIrGestionUsuarios.Size = new Size(119, 23);
            btnIrGestionUsuarios.TabIndex = 10;
            btnIrGestionUsuarios.Text = "Gestion de usuarios";
            btnIrGestionUsuarios.UseVisualStyleBackColor = true;
            btnIrGestionUsuarios.Click += btnIrGestionUsuarios_Click;
            // 
            // FormPanelPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnIrGestionUsuarios);
            Controls.Add(btnIrModificarTurnos);
            Controls.Add(btnIrAsignarTurno);
            Controls.Add(btnIrRegistrarMascota);
            Controls.Add(label2);
            Controls.Add(DGVFiltro);
            Controls.Add(btnDr3);
            Controls.Add(btnDr2);
            Controls.Add(btnDr1);
            Controls.Add(btnTodos1);
            Controls.Add(label1);
            Name = "FormPanelPrincipal";
            Text = "FormPanelPrincipal";
            Load += FormPanelPrincipal_Load;
            ((System.ComponentModel.ISupportInitialize)DGVFiltro).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btnTodos1;
        private Button btnDr1;
        private Button btnDr2;
        private Button btnDr3;
        private DataGridView DGVFiltro;
        private Label label2;
        private Button btnIrRegistrarMascota;
        private Button btnIrAsignarTurno;
        private Button btnIrModificarTurnos;
        private Button btnIrGestionUsuarios;
    }
}