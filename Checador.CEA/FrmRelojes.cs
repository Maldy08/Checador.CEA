using Oracle.ManagedDataAccess.Client;

namespace Checador.CEA
{
    public partial class FrmRelojes : Form
    {
        private const string ORACLE_CONN_STRING = "Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST=172.31.74.247)(PORT=1521))(CONNECT_DATA=(SERVICE_NAME=sistem)));User Id=cea;Password=cea;";

        public FrmRelojes()
        {
            InitializeComponent();
            ConfigurarGrid();
            CargarDatos();
        }

        private void ConfigurarGrid()
        {
            // Evento para editar al dar doble click
            dgvRelojes.CellDoubleClick += DgvRelojes_CellDoubleClick;
        }

        private void CargarDatos()
        {
            try
            {
                var lista = new List<RelojChecador>();

                using (var conn = new OracleConnection(ORACLE_CONN_STRING))
                {
                    conn.Open();
                    // Traemos TODOS, incluso los cancelados para poder reactivarlos
                    string sql = @"SELECT ID_CHECADOR, NOMBRE_UBICACION, DIRECCION_IP, PUERTO, MODELO, NUMERO_SERIE, ESTATUS 
                                   FROM NOM_CHECADORES 
                                   ORDER BY ID_CHECADOR";

                    using (var cmd = new OracleCommand(sql, conn))
                    {
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new RelojChecador
                                {
                                    Id = Convert.ToInt32(reader["ID_CHECADOR"]),
                                    Nombre = reader["NOMBRE_UBICACION"]?.ToString(),
                                    Ip = reader["DIRECCION_IP"]?.ToString(),
                                    Puerto = reader["PUERTO"]?.ToString(),
                                    Modelo = reader["MODELO"]?.ToString(),
                                    Serie = reader["NUMERO_SERIE"]?.ToString(),
                                    Estatus = reader["ESTATUS"]?.ToString()
                                });
                            }
                        }
                    }
                }

                dgvRelojes.DataSource = null;
                dgvRelojes.DataSource = lista;

                // Ocultar columnas que no queremos ver o ajustar visuales
                if (dgvRelojes.Columns["Estatus"] != null) dgvRelojes.Columns["Estatus"].Visible = false; // Ocultamos la letra 'A'
                if (dgvRelojes.Columns["EstatusDescripcion"] != null) dgvRelojes.Columns["EstatusDescripcion"].HeaderText = "Estatus";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar relojes: {ex.Message}");
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            // Abrimos el formulario de detalle VACÍO (modo nuevo)
            FrmDetalleReloj frm = new FrmDetalleReloj();
            frm.StartPosition = FormStartPosition.CenterParent;
            if (frm.ShowDialog() == DialogResult.OK)
            {
                CargarDatos(); // Recargar grid si guardó
            }
        }

        private void DgvRelojes_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return; // Click en cabecera

            // Recuperamos el objeto de la fila seleccionada
            var relojSeleccionado = (RelojChecador)dgvRelojes.Rows[e.RowIndex].DataBoundItem;

            // Abrimos el formulario de detalle CON DATOS (modo edición)
            FrmDetalleReloj frm = new FrmDetalleReloj(relojSeleccionado);
            frm.StartPosition = FormStartPosition.CenterParent;
            if (frm.ShowDialog() == DialogResult.OK)
            {
                CargarDatos(); // Recargar grid si hubo cambios
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            // 1. Validar que haya una fila seleccionada
            if (dgvRelojes.CurrentRow == null)
            {
                MessageBox.Show("Por favor, selecciona un reloj de la lista.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Obtener el objeto "RelojChecador" de la fila seleccionada
            // (La propiedad DataBoundItem tiene el objeto completo que cargamos en la lista)
            var relojSeleccionado = (RelojChecador)dgvRelojes.CurrentRow.DataBoundItem;

            // 3. Abrir el formulario de Detalle pasándole el reloj
            // Al pasarle el objeto, el constructor sabe que es MODO EDICIÓN
            FrmDetalleReloj frm = new FrmDetalleReloj(relojSeleccionado);

            // CENTRARLO: Hacemos lo mismo para que este popup salga centrado
            frm.StartPosition = FormStartPosition.CenterParent;

            // 4. Si el usuario le dio "Guardar" (DialogResult.OK), recargamos la lista
            if (frm.ShowDialog(this) == DialogResult.OK)
            {
                CargarDatos();
            }
        }

        private void btnNuevo_Click_1(object sender, EventArgs e)
        {
            FrmDetalleReloj frm = new FrmDetalleReloj();
            frm.StartPosition = FormStartPosition.CenterParent;
            if (frm.ShowDialog() == DialogResult.OK)
            {
                CargarDatos(); // Recargar grid si guardó
            }

        }

        private void dgvRelojes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}