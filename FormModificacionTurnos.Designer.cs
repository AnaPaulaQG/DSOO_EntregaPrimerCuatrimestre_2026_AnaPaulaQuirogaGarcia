namespace DSOO_EntregaPrimerCuatrimestre_2026
{
    partial class FormModificacionTurnos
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
            btnTodos = new Button();
            btnConfirmados = new Button();
            btnPendientes = new Button();
            btnCancelados = new Button();
            label1 = new Label();
            DGVModifTurnos = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)DGVModifTurnos).BeginInit();
            SuspendLayout();
            // 
            // btnTodos
            // 
            btnTodos.Location = new Point(12, 66);
            btnTodos.Name = "btnTodos";
            btnTodos.Size = new Size(75, 23);
            btnTodos.TabIndex = 0;
            btnTodos.Text = "Todos";
            btnTodos.UseVisualStyleBackColor = true;
            btnTodos.Click += btnTodos_Click;
            // 
            // btnConfirmados
            // 
            btnConfirmados.Location = new Point(93, 66);
            btnConfirmados.Name = "btnConfirmados";
            btnConfirmados.Size = new Size(87, 23);
            btnConfirmados.TabIndex = 1;
            btnConfirmados.Text = "Confirmados";
            btnConfirmados.UseVisualStyleBackColor = true;
            btnConfirmados.Click += btnConfirmados_Click;
            // 
            // btnPendientes
            // 
            btnPendientes.Location = new Point(186, 66);
            btnPendientes.Name = "btnPendientes";
            btnPendientes.Size = new Size(75, 23);
            btnPendientes.TabIndex = 2;
            btnPendientes.Text = "Pendientes";
            btnPendientes.UseVisualStyleBackColor = true;
            btnPendientes.Click += btnPendientes_Click;
            // 
            // btnCancelados
            // 
            btnCancelados.Location = new Point(267, 66);
            btnCancelados.Name = "btnCancelados";
            btnCancelados.Size = new Size(77, 23);
            btnCancelados.TabIndex = 3;
            btnCancelados.Text = "Cancelados";
            btnCancelados.UseVisualStyleBackColor = true;
            btnCancelados.Click += btnCancelados_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 27);
            label1.Name = "label1";
            label1.Size = new Size(158, 15);
            label1.TabIndex = 4;
            label1.Text = "Cancelar/modificar un turno";
            // 
            // DGVModifTurnos
            // 
            DGVModifTurnos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DGVModifTurnos.Location = new Point(12, 106);
            DGVModifTurnos.Name = "DGVModifTurnos";
            DGVModifTurnos.Size = new Size(776, 215);
            DGVModifTurnos.TabIndex = 5;
            DGVModifTurnos.CellContentClick += DGVModifTurnos_CellContentClick;
            // 
            // FormModificacionTurnos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(DGVModifTurnos);
            Controls.Add(label1);
            Controls.Add(btnCancelados);
            Controls.Add(btnPendientes);
            Controls.Add(btnConfirmados);
            Controls.Add(btnTodos);
            Name = "FormModificacionTurnos";
            Text = "FormModificacionTurnos";
            Load += FormModificacionTurnos_Load;
            ((System.ComponentModel.ISupportInitialize)DGVModifTurnos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnTodos;
        private Button btnConfirmados;
        private Button btnPendientes;
        private Button btnCancelados;
        private Label label1;
        private DataGridView DGVModifTurnos;
    }
}