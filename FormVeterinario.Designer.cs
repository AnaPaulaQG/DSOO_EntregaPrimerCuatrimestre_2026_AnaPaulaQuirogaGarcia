namespace DSOO_EntregaPrimerCuatrimestre_2026
{
    partial class FormVeterinario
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
            btnTodos2 = new Button();
            label2 = new Label();
            btnDoctor = new Button();
            btnDoctor1 = new Button();
            btnDoctor2 = new Button();
            DGVFormVet = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)DGVFormVet).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 21);
            label1.Name = "label1";
            label1.Size = new Size(163, 15);
            label1.TabIndex = 0;
            label1.Text = "Panel principal del veterinario";
            // 
            // btnTodos2
            // 
            btnTodos2.Location = new Point(12, 76);
            btnTodos2.Name = "btnTodos2";
            btnTodos2.Size = new Size(75, 23);
            btnTodos2.TabIndex = 1;
            btnTodos2.Text = "Todos";
            btnTodos2.UseVisualStyleBackColor = true;
            btnTodos2.Click += btnTodos2_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 58);
            label2.Name = "label2";
            label2.Size = new Size(82, 15);
            label2.TabIndex = 2;
            label2.Text = "Turnos del dia";
            // 
            // btnDoctor
            // 
            btnDoctor.Location = new Point(93, 76);
            btnDoctor.Name = "btnDoctor";
            btnDoctor.Size = new Size(75, 23);
            btnDoctor.TabIndex = 3;
            btnDoctor.Text = "Dr.Ibañez";
            btnDoctor.UseVisualStyleBackColor = true;
            btnDoctor.Click += btnDoctor_Click;
            // 
            // btnDoctor1
            // 
            btnDoctor1.Location = new Point(174, 76);
            btnDoctor1.Name = "btnDoctor1";
            btnDoctor1.Size = new Size(75, 23);
            btnDoctor1.TabIndex = 4;
            btnDoctor1.Text = "Dra.Garcia";
            btnDoctor1.UseVisualStyleBackColor = true;
            btnDoctor1.Click += btnDoctor1_Click;
            // 
            // btnDoctor2
            // 
            btnDoctor2.Location = new Point(255, 76);
            btnDoctor2.Name = "btnDoctor2";
            btnDoctor2.Size = new Size(79, 23);
            btnDoctor2.TabIndex = 5;
            btnDoctor2.Text = "Dra.Romero";
            btnDoctor2.UseVisualStyleBackColor = true;
            btnDoctor2.Click += btnDoctor2_Click;
            // 
            // DGVFormVet
            // 
            DGVFormVet.AllowUserToOrderColumns = true;
            DGVFormVet.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DGVFormVet.Location = new Point(12, 116);
            DGVFormVet.Name = "DGVFormVet";
            DGVFormVet.Size = new Size(441, 206);
            DGVFormVet.TabIndex = 6;
            // 
            // FormVeterinario
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(DGVFormVet);
            Controls.Add(btnDoctor2);
            Controls.Add(btnDoctor1);
            Controls.Add(btnDoctor);
            Controls.Add(label2);
            Controls.Add(btnTodos2);
            Controls.Add(label1);
            Name = "FormVeterinario";
            Text = "FormVeterinario";
            ((System.ComponentModel.ISupportInitialize)DGVFormVet).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btnTodos2;
        private Label label2;
        private Button btnDoctor;
        private Button btnDoctor1;
        private Button btnDoctor2;
        private DataGridView DGVFormVet;
    }
}