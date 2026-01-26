using Oracle.ManagedDataAccess.Client;
using System.Net.Sockets;

namespace Checador.CEA
{
    public partial class FrmDetalleReloj : Form
    {
        private const string ORACLE_CONN_STRING = "Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST=172.31.74.247)(PORT=1521))(CONNECT_DATA=(SERVICE_NAME=sistem)));User Id=cea;Password=cea;";

        public int? IdReloj { get; set; } = null; // Si es null, es NUEVO. Si tiene valor, es EDICION.

        public FrmDetalleReloj(RelojChecador reloj = null)
        {
            InitializeComponent();
            ConfigurarCombo();

            if (reloj != null)
            {
                // MODO EDICIÓN: Cargar datos
                IdReloj = reloj.Id;
                txtNombre.Text = reloj.Nombre;
                txtIp.Text = reloj.Ip;
                txtPuerto.Text = reloj.Puerto;
                txtModelo.Text = reloj.Modelo;
                txtSerie.Text = reloj.Serie;
                cmbEstatus.SelectedIndex = reloj.Estatus == "A" ? 0 : 1;
                this.Text = $"Editar Reloj #{reloj.Id}";
            }
            else
            {
                // MODO NUEVO
                this.Text = "Nuevo Reloj Checador";
                cmbEstatus.SelectedIndex = 0; // Default Activo
            }
        }

        private void ConfigurarCombo()
        {
            cmbEstatus.Items.Clear();
            cmbEstatus.Items.Add("ACTIVO");     // Indice 0 -> 'A'
            cmbEstatus.Items.Add("INACTIVO");  // Indice 1 -> 'I'
            cmbEstatus.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            // Validaciones básicas
            if (string.IsNullOrWhiteSpace(txtNombre.Text)) { MessageBox.Show("El nombre es requerido."); return; }
            if (string.IsNullOrWhiteSpace(txtIp.Text)) { MessageBox.Show("La IP es requerida."); return; }

            string estatusDb = cmbEstatus.SelectedIndex == 0 ? "A" : "I";

            try
            {
                using (var conn = new OracleConnection(ORACLE_CONN_STRING))
                {
                    conn.Open();
                    using (var cmd = new OracleCommand())
                    {
                        cmd.Connection = conn;
                        cmd.BindByName = true;

                        if (IdReloj == null)
                        {
                            // --- INSERTAR NUEVO ---
                            // Obtenemos el siguiente ID (MAX + 1)
                            cmd.CommandText = "SELECT NVL(MAX(ID_CHECADOR), 0) + 1 FROM NOM_CHECADORES";
                            int nuevoId = Convert.ToInt32(cmd.ExecuteScalar());

                            cmd.CommandText = @"INSERT INTO NOM_CHECADORES 
                                               (ID_CHECADOR, NOMBRE_UBICACION, DIRECCION_IP, PUERTO, MODELO, NUMERO_SERIE, ESTATUS)
                                               VALUES 
                                               (:Id, :Nombre, :Ip, :Puerto, :Modelo, :Serie, :Estatus)";
                            cmd.Parameters.Add("Id", nuevoId);
                        }
                        else
                        {
                            // --- ACTUALIZAR EXISTENTE ---
                            cmd.CommandText = @"UPDATE NOM_CHECADORES SET 
                                                NOMBRE_UBICACION = :Nombre,
                                                DIRECCION_IP = :Ip,
                                                PUERTO = :Puerto,
                                                MODELO = :Modelo,
                                                NUMERO_SERIE = :Serie,
                                                ESTATUS = :Estatus
                                                WHERE ID_CHECADOR = :Id";
                            cmd.Parameters.Add("Id", IdReloj);
                        }

                        // Parámetros comunes
                        cmd.Parameters.Add("Nombre", txtNombre.Text.Trim());
                        cmd.Parameters.Add("Ip", txtIp.Text.Trim());
                        cmd.Parameters.Add("Puerto", txtPuerto.Text.Trim());
                        cmd.Parameters.Add("Modelo", txtModelo.Text.Trim());
                        cmd.Parameters.Add("Serie", txtSerie.Text.Trim());
                        cmd.Parameters.Add("Estatus", estatusDb);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Datos guardados correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK; // Esto avisa al formulario padre que recargue
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGuardar_Click_1(object sender, EventArgs e)
        {
            btnGuardar_Click(sender, e);
        }

        private void btnCancelar_Click_1(object sender, EventArgs e)
        {

        }

        private void FrmDetalleReloj_Load(object sender, EventArgs e)
        {

        }

        private  async void btnProbar_Click(object sender, EventArgs e)
        {
            string ip = txtIp.Text.Trim();
            string puertoStr = txtPuerto.Text.Trim();

            if (string.IsNullOrEmpty(ip))
            {
                MessageBox.Show("Escribe una IP primero.", "Falta Datos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Puerto default 80 si está vacío
            int puerto = int.TryParse(puertoStr, out int p) ? p : 80;

            btnProbar.Enabled = false;
            btnProbar.Text = "Probando...";
            Cursor = Cursors.WaitCursor;

            try
            {
                // Intentamos conectar al SOCKET real (IP:Puerto)
                // Esto valida que el cable esté conectado Y que el servicio web del reloj esté arriba.
                bool exito = await Task.Run(() =>
                {
                    try
                    {
                        using (var cliente = new TcpClient())
                        {
                            // Damos 3 segundos de timeout máximo para no congelar la pantalla
                            var resultado = cliente.BeginConnect(ip, puerto, null, null);
                            var success = resultado.AsyncWaitHandle.WaitOne(TimeSpan.FromSeconds(3));
                            if (!success) return false;

                            cliente.EndConnect(resultado);
                            return true;
                        }
                    }
                    catch
                    {
                        return false;
                    }
                });

                if (exito)
                {
                    MessageBox.Show($"¡Conexión Exitosa!\n\nEl dispositivo en {ip}:{puerto} responde correctamente.",
                        "Prueba Superada", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show($"No se pudo conectar a {ip}:{puerto}.\n\nVerifique:\n1. Que el reloj esté encendido.\n2. Que la IP sea correcta.\n3. Que el puerto no esté bloqueado.",
                        "Fallo de Conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            finally
            {
                btnProbar.Enabled = true;
                btnProbar.Text = "Probar Conexión";
                Cursor = Cursors.Default;
            }
        }
    }
}