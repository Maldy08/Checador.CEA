namespace Checador.CEA
{
    partial class FrmRelojes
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
            dgvRelojes = new DataGridView();
            btnNuevo = new Button();
            btnEditar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvRelojes).BeginInit();
            SuspendLayout();
            // 
            // dgvRelojes
            // 
            dgvRelojes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRelojes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRelojes.Location = new Point(12, 12);
            dgvRelojes.Name = "dgvRelojes";
            dgvRelojes.ReadOnly = true;
            dgvRelojes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRelojes.Size = new Size(628, 192);
            dgvRelojes.TabIndex = 0;
            dgvRelojes.CellContentClick += dgvRelojes_CellContentClick;
            // 
            // btnNuevo
            // 
            btnNuevo.Location = new Point(464, 214);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(85, 51);
            btnNuevo.TabIndex = 1;
            btnNuevo.Text = "Nuevo";
            btnNuevo.UseVisualStyleBackColor = true;
            btnNuevo.Click += btnNuevo_Click_1;
            // 
            // btnEditar
            // 
            btnEditar.Location = new Point(555, 214);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(85, 51);
            btnEditar.TabIndex = 2;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = true;
            btnEditar.Click += btnEditar_Click;
            // 
            // FrmRelojes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(652, 271);
            Controls.Add(btnEditar);
            Controls.Add(btnNuevo);
            Controls.Add(dgvRelojes);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmRelojes";
            Text = "FrmRelojes";
            ((System.ComponentModel.ISupportInitialize)dgvRelojes).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvRelojes;
        private Button btnNuevo;
        private Button btnEditar;
    }
}