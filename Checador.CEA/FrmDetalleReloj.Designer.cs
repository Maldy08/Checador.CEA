namespace Checador.CEA
{
    partial class FrmDetalleReloj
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
            txtNombre = new TextBox();
            txtIp = new TextBox();
            txtPuerto = new TextBox();
            txtModelo = new TextBox();
            txtSerie = new TextBox();
            btnGuardar = new Button();
            btnCancelar = new Button();
            cmbEstatus = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            btnProbar = new Button();
            SuspendLayout();
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(31, 30);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(147, 23);
            txtNombre.TabIndex = 0;
            // 
            // txtIp
            // 
            txtIp.Location = new Point(198, 30);
            txtIp.Name = "txtIp";
            txtIp.Size = new Size(100, 23);
            txtIp.TabIndex = 1;
            // 
            // txtPuerto
            // 
            txtPuerto.Location = new Point(320, 30);
            txtPuerto.Name = "txtPuerto";
            txtPuerto.Size = new Size(53, 23);
            txtPuerto.TabIndex = 2;
            // 
            // txtModelo
            // 
            txtModelo.Location = new Point(393, 30);
            txtModelo.Name = "txtModelo";
            txtModelo.Size = new Size(100, 23);
            txtModelo.TabIndex = 3;
            // 
            // txtSerie
            // 
            txtSerie.Location = new Point(514, 30);
            txtSerie.Name = "txtSerie";
            txtSerie.Size = new Size(100, 23);
            txtSerie.TabIndex = 4;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(529, 78);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(97, 46);
            btnGuardar.TabIndex = 5;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click_1;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(632, 77);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(97, 48);
            btnCancelar.TabIndex = 6;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click_1;
            // 
            // cmbEstatus
            // 
            cmbEstatus.FormattingEnabled = true;
            cmbEstatus.Items.AddRange(new object[] { "ACTIVO", "INACTIVO" });
            cmbEstatus.Location = new Point(620, 30);
            cmbEstatus.Name = "cmbEstatus";
            cmbEstatus.Size = new Size(109, 23);
            cmbEstatus.TabIndex = 7;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(31, 12);
            label1.Name = "label1";
            label1.Size = new Size(54, 15);
            label1.TabIndex = 8;
            label1.Text = "Nombre:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(198, 12);
            label2.Name = "label2";
            label2.Size = new Size(20, 15);
            label2.TabIndex = 9;
            label2.Text = "Ip:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(320, 12);
            label3.Name = "label3";
            label3.Size = new Size(45, 15);
            label3.TabIndex = 10;
            label3.Text = "Puerto:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(393, 12);
            label4.Name = "label4";
            label4.Size = new Size(51, 15);
            label4.TabIndex = 11;
            label4.Text = "Modelo:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(514, 12);
            label5.Name = "label5";
            label5.Size = new Size(35, 15);
            label5.TabIndex = 12;
            label5.Text = "Serie:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(620, 12);
            label6.Name = "label6";
            label6.Size = new Size(47, 15);
            label6.TabIndex = 13;
            label6.Text = "Estatus:";
            // 
            // btnProbar
            // 
            btnProbar.Location = new Point(31, 90);
            btnProbar.Name = "btnProbar";
            btnProbar.Size = new Size(121, 23);
            btnProbar.TabIndex = 14;
            btnProbar.Text = "Probar conexion";
            btnProbar.UseVisualStyleBackColor = true;
            btnProbar.Click += btnProbar_Click;
            // 
            // FrmDetalleReloj
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(742, 135);
            Controls.Add(btnProbar);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(cmbEstatus);
            Controls.Add(btnCancelar);
            Controls.Add(btnGuardar);
            Controls.Add(txtSerie);
            Controls.Add(txtModelo);
            Controls.Add(txtPuerto);
            Controls.Add(txtIp);
            Controls.Add(txtNombre);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmDetalleReloj";
            Text = "FrmDetalleReloj";
            Load += FrmDetalleReloj_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtNombre;
        private TextBox txtIp;
        private TextBox txtPuerto;
        private TextBox txtModelo;
        private TextBox txtSerie;
        private Button btnGuardar;
        private Button btnCancelar;
        private ComboBox cmbEstatus;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Button btnProbar;
    }
}