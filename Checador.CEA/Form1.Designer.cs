
namespace Checador.CEA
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
            dtpInicio = new DateTimePicker();
            dtpFin = new DateTimePicker();
            btnConsultar = new Button();
            dgvResultados = new DataGridView();
            cmbDispositivo = new ComboBox();
            cmbTipoNomina = new ComboBox();
            cmbEjercicio = new ComboBox();
            cmbPeriodos = new ComboBox();
            flowPanelDispositivos = new FlowLayoutPanel();
            btnExportar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvResultados).BeginInit();
            SuspendLayout();
            // 
            // dtpInicio
            // 
            dtpInicio.CustomFormat = "yyyy-MM-dd HH:mm:ss";
            dtpInicio.Format = DateTimePickerFormat.Custom;
            dtpInicio.Location = new Point(107, 480);
            dtpInicio.Name = "dtpInicio";
            dtpInicio.Size = new Size(200, 23);
            dtpInicio.TabIndex = 0;
            // 
            // dtpFin
            // 
            dtpFin.CustomFormat = "yyyy-MM-dd HH:mm:ss";
            dtpFin.Format = DateTimePickerFormat.Custom;
            dtpFin.Location = new Point(332, 480);
            dtpFin.Name = "dtpFin";
            dtpFin.Size = new Size(200, 23);
            dtpFin.TabIndex = 1;
            // 
            // btnConsultar
            // 
            btnConsultar.Location = new Point(469, 24);
            btnConsultar.Name = "btnConsultar";
            btnConsultar.Size = new Size(92, 32);
            btnConsultar.TabIndex = 2;
            btnConsultar.Text = "Descargar";
            btnConsultar.Click += btnConsultar_Click_1;
            // 
            // dgvResultados
            // 
            dgvResultados.AllowUserToAddRows = false;
            dgvResultados.AllowUserToDeleteRows = false;
            dgvResultados.AllowUserToResizeColumns = false;
            dgvResultados.AllowUserToResizeRows = false;
            dgvResultados.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvResultados.Location = new Point(12, 385);
            dgvResultados.Name = "dgvResultados";
            dgvResultados.ReadOnly = true;
            dgvResultados.Size = new Size(597, 246);
            dgvResultados.TabIndex = 3;
            dgvResultados.Visible = false;
            // 
            // cmbDispositivo
            // 
            cmbDispositivo.FormattingEnabled = true;
            cmbDispositivo.Location = new Point(441, 500);
            cmbDispositivo.Name = "cmbDispositivo";
            cmbDispositivo.Size = new Size(91, 23);
            cmbDispositivo.TabIndex = 4;
            cmbDispositivo.Visible = false;
            // 
            // cmbTipoNomina
            // 
            cmbTipoNomina.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipoNomina.FormattingEnabled = true;
            cmbTipoNomina.Location = new Point(117, 30);
            cmbTipoNomina.Name = "cmbTipoNomina";
            cmbTipoNomina.Size = new Size(113, 23);
            cmbTipoNomina.TabIndex = 5;
            // 
            // cmbEjercicio
            // 
            cmbEjercicio.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEjercicio.FormattingEnabled = true;
            cmbEjercicio.Location = new Point(33, 30);
            cmbEjercicio.Name = "cmbEjercicio";
            cmbEjercicio.Size = new Size(70, 23);
            cmbEjercicio.TabIndex = 6;
            // 
            // cmbPeriodos
            // 
            cmbPeriodos.FormattingEnabled = true;
            cmbPeriodos.Location = new Point(236, 30);
            cmbPeriodos.Name = "cmbPeriodos";
            cmbPeriodos.Size = new Size(223, 23);
            cmbPeriodos.TabIndex = 7;
            // 
            // flowPanelDispositivos
            // 
            flowPanelDispositivos.Location = new Point(33, 81);
            flowPanelDispositivos.Name = "flowPanelDispositivos";
            flowPanelDispositivos.Size = new Size(528, 281);
            flowPanelDispositivos.TabIndex = 8;
            // 
            // btnExportar
            // 
            btnExportar.Location = new Point(33, 368);
            btnExportar.Name = "btnExportar";
            btnExportar.Size = new Size(98, 40);
            btnExportar.TabIndex = 9;
            btnExportar.Text = "Exportar XLS";
            btnExportar.UseVisualStyleBackColor = true;
            btnExportar.Click += btnExportar_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(572, 410);
            Controls.Add(btnExportar);
            Controls.Add(flowPanelDispositivos);
            Controls.Add(cmbPeriodos);
            Controls.Add(cmbEjercicio);
            Controls.Add(cmbTipoNomina);
            Controls.Add(cmbDispositivo);
            Controls.Add(dgvResultados);
            Controls.Add(btnConsultar);
            Controls.Add(dtpFin);
            Controls.Add(dtpInicio);
            MaximizeBox = false;
            Name = "Form1";
            Text = "Descargar registros checadores";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvResultados).EndInit();
            ResumeLayout(false);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //
        }

        #endregion

        private DateTimePicker dtpInicio;
        private DateTimePicker dtpFin;
        private Button btnConsultar;
        private DataGridView dgvResultados;
        private ComboBox cmbDispositivo;
        private ComboBox cmbTipoNomina;
        private ComboBox cmbEjercicio;
        private ComboBox cmbPeriodos;
        private FlowLayoutPanel flowPanelDispositivos;
        private Button btnExportar;
    }
}
