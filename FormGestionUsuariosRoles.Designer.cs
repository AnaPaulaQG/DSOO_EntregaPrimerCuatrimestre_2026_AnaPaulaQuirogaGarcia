namespace DSOO_EntregaPrimerCuatrimestre_2026
{
    partial class FormGestionUsuariosRoles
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
            txtUsuario = new TextBox();
            label2 = new Label();
            DGVGestion = new DataGridView();
            btnAgregar = new Button();
            ((System.ComponentModel.ISupportInitialize)DGVGestion).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 27);
            label1.Name = "label1";
            label1.Size = new Size(170, 15);
            label1.TabIndex = 0;
            label1.Text = "Gestion de usuarios y permisos";
            // 
            // txtUsuario
            // 
            txtUsuario.Location = new Point(12, 94);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(100, 23);
            txtUsuario.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 76);
            label2.Name = "label2";
            label2.Size = new Size(47, 15);
            label2.TabIndex = 2;
            label2.Text = "Usuario";
            // 
            // DGVGestion
            // 
            DGVGestion.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DGVGestion.Location = new Point(12, 144);
            DGVGestion.Name = "DGVGestion";
            DGVGestion.Size = new Size(516, 204);
            DGVGestion.TabIndex = 3;
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(545, 144);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(99, 23);
            btnAgregar.TabIndex = 4;
            btnAgregar.Text = "Agregar usuario";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // FormGestionUsuariosRoles
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnAgregar);
            Controls.Add(DGVGestion);
            Controls.Add(label2);
            Controls.Add(txtUsuario);
            Controls.Add(label1);
            Name = "FormGestionUsuariosRoles";
            Text = "FormGestionUsuariosRoles";
            ((System.ComponentModel.ISupportInitialize)DGVGestion).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtUsuario;
        private Label label2;
        private DataGridView DGVGestion;
        private Button btnAgregar;
    }
}