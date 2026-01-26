using ClosedXML.Excel;
using Oracle.ManagedDataAccess.Client;
using System.Data;
using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Checador.CEA
{
    public partial class Form1 : Form
    {
        // ==========================================
        // 1. CONFIGURACIÓN Y CONSTANTES
        // ==========================================
        private const string USER_CHECADOR = "admin";
        private const string PASS_CHECADOR = "a1b2c3d4e5";

        private const string ORACLE_CONN_STRING = "Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST=172.31.74.247)(PORT=1521))(CONNECT_DATA=(SERVICE_NAME=sistem)));User Id=cea;Password=cea;";
        private const string URL_API_LOCAL = "http://200.56.97.5:7281";

        private List<DispositivoInfo> _misDispositivos = new List<DispositivoInfo>();
        private Dictionary<string, DispositivoCard> _mapaControles = new Dictionary<string, DispositivoCard>();

        // --- VARIABLES PARA EL MENÚ ---
        private MenuStrip menuPrincipal;
        private ToolStripMenuItem menuMantenimiento;
        private ToolStripMenuItem itemRelojes;

        public Form1()
        {
            InitializeComponent();

            // 1. Primero configuramos el Menú (para que quede hasta arriba)
            ConfigurarMenu();

            // 2. Luego la UI normal
            ConfigurarUI();
        }

        // ==========================================
        // NUEVO MÉTODO: CONFIGURACIÓN DEL MENÚ
        // ==========================================
        private void ConfigurarMenu()
        {
            // Inicializar componentes del menú
            menuPrincipal = new MenuStrip();
            menuMantenimiento = new ToolStripMenuItem("Mantenimiento");
            itemRelojes = new ToolStripMenuItem("Relojes Checadores");

            // Configurar icono o propiedades si quisieras (opcional)
            // itemRelojes.ShortcutKeys = Keys.Control | Keys.R; // Ejemplo de atajo

            // Evento Click del botón Relojes Checadores
            itemRelojes.Click += ItemRelojes_Click;

            // Armar la jerarquía
            menuMantenimiento.DropDownItems.Add(itemRelojes); // Meter "Relojes" dentro de "Mantenimiento"
            menuPrincipal.Items.Add(menuMantenimiento);       // Meter "Mantenimiento" en la barra principal

            // Agregar al Formulario
            this.MainMenuStrip = menuPrincipal;
            this.Controls.Add(menuPrincipal);
        }

        // Evento temporal para probar que el menú funciona
        private void ItemRelojes_Click(object sender, EventArgs e)
        {
            // Abrir el formulario de gestión de relojes
            FrmRelojes frm = new FrmRelojes();
            frm.StartPosition = FormStartPosition.CenterParent;
            frm.ShowDialog(); 

            ConfigurarUI();
        }

        // ==========================================
        // 2. CONFIGURACIÓN UI (EXISTENTE)
        // ==========================================
        private void ConfigurarUI()
        {
            CargarDispositivosDesdeBD();

            // Ajuste visual: Movemos un poco el panel hacia abajo si el menú lo tapa
            // (Aunque el MenuStrip suele empujar todo automáticamente, esto es por seguridad)
            if (flowPanelDispositivos.Top < 30) flowPanelDispositivos.Top = 30;

            flowPanelDispositivos.Controls.Clear();
            flowPanelDispositivos.AutoScroll = true;
            _mapaControles.Clear();

            if (_misDispositivos.Count == 0)
            {
                Label lblVacio = new Label { Text = "No hay relojes activos (Estatus 'A').", AutoSize = true, ForeColor = Color.Red, Font = new Font(this.Font, FontStyle.Bold) };
                flowPanelDispositivos.Controls.Add(lblVacio);
            }

            foreach (var disp in _misDispositivos)
            {
                var card = new DispositivoCard(disp.Nombre);
                _mapaControles.Add(disp.Nombre, card);
                flowPanelDispositivos.Controls.Add(card);
            }

            // Configuracion de combos (sin cambios)
            cmbEjercicio.DisplayMember = "Nombre";
            cmbEjercicio.ValueMember = "Id";
            cmbEjercicio.Items.Add(new OpcionCombo { Id = 2024, Nombre = "2024" });
            cmbEjercicio.Items.Add(new OpcionCombo { Id = 2025, Nombre = "2025" });
            cmbEjercicio.Items.Add(new OpcionCombo { Id = 2026, Nombre = "2026" });
            cmbEjercicio.SelectedIndex = 1;

            cmbTipoNomina.DisplayMember = "Nombre";
            cmbTipoNomina.ValueMember = "Id";
            cmbTipoNomina.Items.Add(new OpcionCombo { Id = 1, Nombre = "SUELDOS" });
            cmbTipoNomina.Items.Add(new OpcionCombo { Id = 2, Nombre = "COMPENSACION" });
            cmbTipoNomina.SelectedIndex = 0;

            cmbPeriodos.DisplayMember = "Descripcion";
            cmbPeriodos.ValueMember = "PerNom";
            cmbPeriodos.DropDownStyle = ComboBoxStyle.DropDownList;

            cmbEjercicio.SelectedIndexChanged += async (s, e) => await CargarPeriodos();
            cmbTipoNomina.SelectedIndexChanged += async (s, e) => await CargarPeriodos();
            cmbPeriodos.SelectedIndexChanged += async (s, e) => await VerificarHistorialEnBaseDeDatos();

            _ = CargarPeriodos();
        }

        // ... [EL RESTO DE TU CÓDIGO PERMANECE IGUAL: CargarDispositivosDesdeBD, ProcesarDatos, etc.] ...
        // ... (Para no hacer el mensaje kilométrico, asumo que mantienes el resto de los métodos privados abajo igual) ...

        // SOLO POR SI ACASO, TE PONGO LOS MÉTODOS CLAVE QUE SIGUEN IGUAL AQUI ABAJO PARA QUE NO SE PIERDAN AL COPIAR:

        private void CargarDispositivosDesdeBD()
        {
            _misDispositivos.Clear();
            try
            {
                using (var conn = new OracleConnection(ORACLE_CONN_STRING))
                {
                    conn.Open();
                    string sql = @"SELECT ID_CHECADOR, NOMBRE_UBICACION, DIRECCION_IP, PUERTO FROM NOM_CHECADORES WHERE ESTATUS = 'A' ORDER BY ID_CHECADOR";
                    using (var cmd = new OracleCommand(sql, conn))
                    {
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int id = Convert.ToInt32(reader["ID_CHECADOR"]);
                                string nombre = reader["NOMBRE_UBICACION"]?.ToString() ?? "Sin Nombre";
                                string ip = reader["DIRECCION_IP"]?.ToString();
                                string puerto = reader["PUERTO"]?.ToString();
                                string urlBase = (string.IsNullOrEmpty(puerto) || puerto == "80") ? $"http://{ip}" : $"http://{ip}:{puerto}";
                                _misDispositivos.Add(new DispositivoInfo { IdBd = id, Nombre = nombre, Url = urlBase });
                            }
                        }
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show($"Error carga relojes: {ex.Message}"); }
        }

        private async Task CargarPeriodos()
        {
            if (cmbEjercicio.SelectedItem == null || cmbTipoNomina.SelectedItem == null) return;
            int ejercicio = ((OpcionCombo)cmbEjercicio.SelectedItem).Id;
            int tipoNomina = ((OpcionCombo)cmbTipoNomina.SelectedItem).Id;
            string url = $"{URL_API_LOCAL}/api/NomPeriodos/GetNomPeriodosByTipoNomEjercicio/{tipoNomina}/{ejercicio}";

            try
            {
                using (var client = new HttpClient())
                {
                    var response = await client.GetAsync(url);
                    if (response.IsSuccessStatusCode)
                    {
                        var result = await response.Content.ReadFromJsonAsync<ApiResponse<List<NomPeriodoDto>>>();
                        cmbPeriodos.Items.Clear();
                        if (result?.Data != null)
                        {
                            foreach (var p in result.Data) cmbPeriodos.Items.Add(p);
                            if (cmbPeriodos.Items.Count > 0) cmbPeriodos.SelectedIndex = 0;
                        }
                    }
                }
            }
            catch { }
        }

        private async Task VerificarHistorialEnBaseDeDatos()
        {
            if (cmbPeriodos.SelectedItem == null || cmbEjercicio.SelectedItem == null) return;
            foreach (var card in _mapaControles.Values) card.PonerSinDatos();

            int periodo = ((NomPeriodoDto)cmbPeriodos.SelectedItem).PerNom;
            int ejercicio = ((OpcionCombo)cmbEjercicio.SelectedItem).Id;

            await Task.Run(() =>
            {
                try
                {
                    using (var conn = new OracleConnection(ORACLE_CONN_STRING))
                    {
                        conn.Open();
                        string sql = @"SELECT ID_CHECADOR, ESTATUS, MENSAJE, FECHA_EJECUCION FROM (SELECT ID_CHECADOR, ESTATUS, MENSAJE, FECHA_EJECUCION, ROW_NUMBER() OVER (PARTITION BY ID_CHECADOR ORDER BY ID_LECTURA DESC) as RN FROM NOM_CHECADORES_LECTURA WHERE PERIODO_NOMINA = :Periodo AND EJERCICIO = :Ejercicio) WHERE RN = 1";
                        using (var cmd = new OracleCommand(sql, conn))
                        {
                            cmd.Parameters.Add("Periodo", OracleDbType.Int32).Value = periodo;
                            cmd.Parameters.Add("Ejercicio", OracleDbType.Int32).Value = ejercicio;
                            using (var reader = cmd.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    int idBd = Convert.ToInt32(reader["ID_CHECADOR"]);
                                    int estatus = Convert.ToInt32(reader["ESTATUS"]);
                                    string mensaje = reader["MENSAJE"]?.ToString() ?? "";
                                    DateTime fecha = Convert.ToDateTime(reader["FECHA_EJECUCION"]);
                                    string fechaStr = fecha.ToString("dd/MM HH:mm");

                                    var dispositivo = _misDispositivos.FirstOrDefault(d => d.IdBd == idBd);
                                    if (dispositivo != null && _mapaControles.ContainsKey(dispositivo.Nombre))
                                    {
                                        this.Invoke(new Action(() =>
                                        {
                                            var card = _mapaControles[dispositivo.Nombre];
                                            if (estatus == 1) card.PonerYaProcesado(mensaje, fechaStr);
                                            else card.PonerIncompleto(mensaje, fechaStr);
                                        }));
                                    }
                                }
                            }
                        }
                    }
                }
                catch (Exception ex) { System.Diagnostics.Debug.WriteLine($"Error Historial: {ex.Message}"); }
            });
        }

        private async void btnConsultar_Click_1(object sender, EventArgs e)
        {
            if (cmbPeriodos.SelectedItem == null) return;

            var periodoObj = (NomPeriodoDto)cmbPeriodos.SelectedItem;
            int ejercicio = ((OpcionCombo)cmbEjercicio.SelectedItem).Id;

            bool existeInfo = await ExisteInformacionPrevia(ejercicio, periodoObj.PerNom);
            if (existeInfo)
            {
                var confirmacion = MessageBox.Show(
                    $"Ya existe información descargada para el Periodo {periodoObj.PerNom} del {ejercicio}.\n\n¿Desea ELIMINAR los registros existentes y descargar nuevamente?",
                    "Confirmar Sobreescritura", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (confirmacion == DialogResult.No) return;
                await BorrarInformacionPrevia(ejercicio, periodoObj.PerNom);
            }

            btnConsultar.Enabled = false;
            dgvResultados.DataSource = null;
            foreach (var card in _mapaControles.Values) card.ResetearEstado();

            var resultadosTotales = new List<AsistenciaGridRow>();
            var sbErrores = new StringBuilder();

            try
            {
                string timeOffset = "-08:00";
                string strInicio = periodoObj.FincDes.AddDays(-2).ToString("yyyy-MM-ddTHH:mm:ss") + timeOffset;
                string strFin = periodoObj.FinciHas.AddDays(3).AddSeconds(-1).ToString("yyyy-MM-ddTHH:mm:ss") + timeOffset;

                dtpInicio.Value = periodoObj.FincDes.AddDays(-2);
                dtpFin.Value = periodoObj.FinciHas.AddDays(3).AddSeconds(-1);

                var requestDto = new AcsEventRequest
                {
                    AcsEventCond = new AcsEventCond
                    {
                        StartTime = strInicio,
                        EndTime = strFin,
                        MaxResults = 100,
                        Minor = 0 // TRAER TODO
                    }
                };

                // TRUCO PARA EVITAR BAD REQUEST CON HIKVISION Y JSON NULOS
                var opcionesJson = new JsonSerializerOptions { DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull };

                foreach (var dispositivo in _misDispositivos)
                {
                    var cardVisual = _mapaControles[dispositivo.Nombre];
                    cardVisual.PonerCargando();
                    await Task.Delay(50);

                    int totalDescargados = 0;
                    int estatus = 0;
                    string mensaje = "";

                    try
                    {
                        string apiUrl = $"{dispositivo.Url}/ISAPI/AccessControl/AcsEvent?format=json";
                        var handler = new HttpClientHandler { Credentials = new NetworkCredential(USER_CHECADOR, PASS_CHECADOR), PreAuthenticate = true };

                        using (var client = new HttpClient(handler))
                        {
                            client.Timeout = TimeSpan.FromSeconds(30);
                            bool hayMasDatos = true;
                            int posicionActual = 0;
                            var todosLosEventos = new List<EventInfo>();

                            while (hayMasDatos)
                            {
                                requestDto.AcsEventCond.SearchResultPosition = posicionActual;
                                // Serialización ESTÁNDAR para compatibilidad
                                string jsonBody = JsonSerializer.Serialize(requestDto);

                                var resp = await client.PostAsync(apiUrl, new StringContent(jsonBody, Encoding.UTF8, "application/json"));
                                if (!resp.IsSuccessStatusCode) throw new Exception($"HTTP {resp.StatusCode}");

                                var data = await resp.Content.ReadFromJsonAsync<AcsEventResponse>();

                                if (data?.AcsEvent?.InfoList != null && data.AcsEvent.InfoList.Count > 0)
                                {
                                    todosLosEventos.AddRange(data.AcsEvent.InfoList);
                                    int recibidosAhora = data.AcsEvent.InfoList.Count;
                                    posicionActual += recibidosAhora;
                                    btnConsultar.Text = $"Leyendo {dispositivo.Nombre}... ({posicionActual})";

                                    if (data.AcsEvent.ResponseStatusString != "MORE") hayMasDatos = false;
                                }
                                else hayMasDatos = false;
                                await Task.Delay(20);
                            }

                            if (todosLosEventos.Count > 0)
                            {
                                // AQUÍ APLICAMOS EL FILTRO DE CLIENTE (75 = Rostro, 38 = Huella)
                                var procesados = ProcesarDatos(todosLosEventos, dispositivo.Nombre, dispositivo.IdBd);
                                resultadosTotales.AddRange(procesados);
                                totalDescargados = procesados.Count;
                            }

                            if (totalDescargados > 0) { estatus = 1; mensaje = "COMPLETADO"; cardVisual.PonerExito(totalDescargados); }
                            else { estatus = 0; mensaje = "SIN REGISTROS"; cardVisual.PonerIncompleto("Sin datos", "0 regs"); }
                        }
                    }
                    catch (Exception ex)
                    {
                        estatus = 0; mensaje = ex.Message;
                        sbErrores.AppendLine($"{dispositivo.Nombre}: {ex.Message}");
                        cardVisual.PonerError(ex.Message);
                    }
                    finally
                    {
                        await Task.Run(() => GuardarLecturaOracle(dispositivo.IdBd, periodoObj.PerNom, estatus, totalDescargados, mensaje, ejercicio));
                    }
                }

                if (resultadosTotales.Count > 0)
                {
                    var listaOrdenada = resultadosTotales.OrderBy(x => x.IdEmpleado).ThenBy(x => x.Fecha).ToList();
                    dgvResultados.DataSource = listaOrdenada;
                    dgvResultados.AutoResizeColumns();
                    await Task.Run(() => GuardarRegistrosEnBaseDeDatos(listaOrdenada, ejercicio, periodoObj.PerNom));
                    MessageBox.Show($"Proceso finalizado.\nRegistros guardados: {listaOrdenada.Count}", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("No se obtuvieron registros válidos (Rostro/Huella).", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                await VerificarHistorialEnBaseDeDatos();
            }
            catch (Exception ex) { MessageBox.Show($"Error General: {ex.Message}"); }
            finally { btnConsultar.Enabled = true; btnConsultar.Text = "Consultar"; }
        }

        private void GuardarRegistrosEnBaseDeDatos(List<AsistenciaGridRow> filas, int anio, int periodo)
        {
            try
            {
                using (var conn = new OracleConnection(ORACLE_CONN_STRING))
                {
                    conn.Open();
                    string sql = @"INSERT INTO NOM_DESCARGA_CHECADAS 
                                   (ANIO, PERIODO_NOMINA, EMP, PRIMER_REGISTRO, ULTIMO_REGISTRO, ID_CHECADOR) 
                                   VALUES (:Anio, :Periodo, :Emp, :Primer, :Ultimo, :IdChecador)";

                    using (var cmd = new OracleCommand(sql, conn))
                    {
                        cmd.BindByName = true;
                        var pAnio = cmd.Parameters.Add("Anio", OracleDbType.Int32);
                        var pPeriodo = cmd.Parameters.Add("Periodo", OracleDbType.Int32);
                        var pEmp = cmd.Parameters.Add("Emp", OracleDbType.Int32);
                        var pPrimer = cmd.Parameters.Add("Primer", OracleDbType.Date);
                        var pUltimo = cmd.Parameters.Add("Ultimo", OracleDbType.Date);
                        var pIdChecador = cmd.Parameters.Add("IdChecador", OracleDbType.Int32);

                        foreach (var row in filas)
                        {
                            pAnio.Value = anio; pPeriodo.Value = periodo;
                            if (int.TryParse(row.IdEmpleado, out int idEmp)) pEmp.Value = idEmp; else pEmp.Value = 0;

                            pPrimer.Value = DateTime.ParseExact($"{row.Fecha} {row.Entrada}", "yyyy-MM-dd HH:mm:ss", null);

                            if (row.Salida == "---") pUltimo.Value = DBNull.Value;
                            else pUltimo.Value = DateTime.ParseExact($"{row.Fecha} {row.Salida}", "yyyy-MM-dd HH:mm:ss", null);

                            pIdChecador.Value = row.IdChecador;

                            cmd.ExecuteNonQuery();
                        }
                    }
                }
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine($"Error insert: {ex.Message}"); }
        }

        private void GuardarLecturaOracle(int idChecador, int periodoNomina, int estatus, int total, string mensaje, int ejercicio)
        {
            try
            {
                using (var conn = new OracleConnection(ORACLE_CONN_STRING))
                {
                    conn.Open();
                    string sql = @"INSERT INTO NOM_CHECADORES_LECTURA (ID_LECTURA, ID_CHECADOR, PERIODO_NOMINA, ESTATUS, TOTAL_REGISTROS, FECHA_EJECUCION, MENSAJE, EJERCICIO) VALUES ((SELECT NVL(MAX(ID_LECTURA), 0) + 1 FROM NOM_CHECADORES_LECTURA), :IdChecador, :Periodo, :Estatus, :Total, CURRENT_TIMESTAMP, :Mensaje, :Ejercicio)";
                    using (var cmd = new OracleCommand(sql, conn))
                    {
                        cmd.BindByName = true;
                        cmd.Parameters.Add("IdChecador", OracleDbType.Int32).Value = idChecador;
                        cmd.Parameters.Add("Periodo", OracleDbType.Int32).Value = periodoNomina;
                        cmd.Parameters.Add("Estatus", OracleDbType.Int32).Value = estatus;
                        cmd.Parameters.Add("Total", OracleDbType.Int32).Value = total;
                        string msgSafe = mensaje.Length > 250 ? mensaje.Substring(0, 250) : mensaje;
                        cmd.Parameters.Add("Mensaje", OracleDbType.Varchar2).Value = msgSafe;
                        cmd.Parameters.Add("Ejercicio", OracleDbType.Int32).Value = ejercicio;
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine($"Error Log: {ex.Message}"); }
        }

        private async Task<bool> ExisteInformacionPrevia(int anio, int periodo)
        {
            return await Task.Run(() =>
            {
                try
                {
                    using (var conn = new OracleConnection(ORACLE_CONN_STRING))
                    {
                        conn.Open();
                        string sql = "SELECT COUNT(*) FROM NOM_DESCARGA_CHECADAS WHERE ANIO = :Anio AND PERIODO_NOMINA = :Periodo";
                        using (var cmd = new OracleCommand(sql, conn))
                        {
                            cmd.Parameters.Add("Anio", OracleDbType.Int32).Value = anio;
                            cmd.Parameters.Add("Periodo", OracleDbType.Int32).Value = periodo;
                            decimal count = (decimal)cmd.ExecuteScalar();
                            return count > 0;
                        }
                    }
                }
                catch { return false; }
            });
        }

        private async Task BorrarInformacionPrevia(int anio, int periodo)
        {
            await Task.Run(() =>
            {
                try
                {
                    using (var conn = new OracleConnection(ORACLE_CONN_STRING))
                    {
                        conn.Open();
                        using (var cmd = new OracleCommand())
                        {
                            cmd.Connection = conn;
                            cmd.BindByName = true;
                            cmd.CommandText = "DELETE FROM NOM_DESCARGA_CHECADAS WHERE ANIO = :Anio AND PERIODO_NOMINA = :Periodo";
                            cmd.Parameters.Add("Anio", OracleDbType.Int32).Value = anio;
                            cmd.Parameters.Add("Periodo", OracleDbType.Int32).Value = periodo;
                            cmd.ExecuteNonQuery();

                            cmd.Parameters.Clear();
                            cmd.CommandText = "DELETE FROM NOM_CHECADORES_LECTURA WHERE EJERCICIO = :Anio AND PERIODO_NOMINA = :Periodo";
                            cmd.Parameters.Add("Anio", OracleDbType.Int32).Value = anio;
                            cmd.Parameters.Add("Periodo", OracleDbType.Int32).Value = periodo;
                            cmd.ExecuteNonQuery();
                        }
                    }
                }
                catch (Exception ex) { MessageBox.Show($"Error al borrar: {ex.Message}"); }
            });
        }

        private List<AsistenciaGridRow> ProcesarDatos(List<EventInfo> datosCrudos, string origen, int idChecador)
        {
            // --- FILTRO DE LIMPIEZA ---
            var datosFiltrados = datosCrudos
                .Where(e => (e.Minor == 75 || e.Minor == 38) &&
                            !string.IsNullOrEmpty(e.EmployeeNoString) &&
                            e.EmployeeNoString != "0")
                .ToList();

            var datosIntermedios = datosFiltrados.Select(info =>
            {
                string idLimpio = info.EmployeeNoString;
                if (int.TryParse(info.EmployeeNoString, out int parsedId))
                {
                    if (info.EmployeeNoString.EndsWith("0") && info.EmployeeNoString.Length > 4)
                        idLimpio = info.EmployeeNoString.Substring(0, info.EmployeeNoString.Length - 1);
                    else
                        idLimpio = parsedId.ToString();
                }
                return new { Id = idLimpio, Nombre = info.Name, FechaHora = DateTime.Parse(info.Time) };
            });

            return datosIntermedios.GroupBy(x => new { x.Id, x.FechaHora.Date })
                .Select(g => new AsistenciaGridRow
                {
                    IdEmpleado = g.Key.Id,
                    Nombre = g.First().Nombre,
                    Fecha = g.Key.Date.ToString("yyyy-MM-dd"),
                    Entrada = g.Min(x => x.FechaHora).ToString("HH:mm:ss"),
                    Salida = g.Count() > 1 ? g.Max(x => x.FechaHora).ToString("HH:mm:ss") : "---",
                    Origen = origen,
                    IdChecador = idChecador
                }).ToList();
        }

        private void btnExportar_Click(object sender, EventArgs e)
        {
            if (dgvResultados.DataSource == null || dgvResultados.Rows.Count == 0) return;

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Excel Workbook|*.xlsx";
            sfd.Title = "Guardar Reporte";
            var periodo = cmbPeriodos.SelectedItem as NomPeriodoDto;
            string nombrePeriodo = periodo != null ? $"Periodo_{periodo.PerNom}" : "Reporte";
            sfd.FileName = $"Asistencia_{nombrePeriodo}_{DateTime.Now:yyyyMMdd}.xlsx";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    btnExportar.Enabled = false;
                    btnExportar.Text = "Generando...";
                    var listaDatos = (List<AsistenciaGridRow>)dgvResultados.DataSource;

                    using (var workbook = new XLWorkbook())
                    {
                        var worksheet = workbook.Worksheets.Add("Asistencias");
                        worksheet.Cell(1, 1).Value = "ID Empleado"; worksheet.Cell(1, 2).Value = "Nombre";
                        worksheet.Cell(1, 3).Value = "Fecha"; worksheet.Cell(1, 4).Value = "Entrada";
                        worksheet.Cell(1, 5).Value = "Salida"; worksheet.Cell(1, 6).Value = "Origen";

                        var header = worksheet.Range(1, 1, 1, 6);
                        header.Style.Font.Bold = true; header.Style.Fill.BackgroundColor = XLColor.LightGray;

                        int row = 2;
                        foreach (var item in listaDatos)
                        {
                            worksheet.Cell(row, 1).Value = item.IdEmpleado;
                            worksheet.Cell(row, 2).Value = item.Nombre;
                            if (DateTime.TryParse(item.Fecha, out DateTime dt)) worksheet.Cell(row, 3).Value = dt; else worksheet.Cell(row, 3).Value = item.Fecha;
                            worksheet.Cell(row, 4).Value = item.Entrada;
                            worksheet.Cell(row, 5).Value = item.Salida;
                            worksheet.Cell(row, 6).Value = item.Origen;
                            if (item.Salida == "---") worksheet.Cell(row, 5).Style.Font.FontColor = XLColor.Red;
                            row++;
                        }
                        worksheet.Columns().AdjustToContents();
                        var table = worksheet.Range(1, 1, row - 1, 6).CreateTable();
                        table.Theme = XLTableTheme.TableStyleLight9;
                        workbook.SaveAs(sfd.FileName);
                    }
                    MessageBox.Show("Exportado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    try { System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(sfd.FileName) { UseShellExecute = true }); } catch { }
                }
                catch (Exception ex) { MessageBox.Show($"Error exportar: {ex.Message}"); }
                finally { btnExportar.Enabled = true; btnExportar.Text = "Exportar a Excel"; }
            }
        }
    }

    // ==========================================
    // 6. CLASES DTO
    // ==========================================
    public class DispositivoInfo { public string Nombre { get; set; } public string Url { get; set; } public int IdBd { get; set; } }
    public class OpcionCombo { public int Id { get; set; } public string Nombre { get; set; } public override string ToString() => Nombre; }
    public class ApiResponse<T> { [JsonPropertyName("data")] public T Data { get; set; } }
    public class NomPeriodoDto
    {
        [JsonPropertyName("perNom")] public int PerNom { get; set; }
        [JsonPropertyName("fincDes")] public DateTime FincDes { get; set; }
        [JsonPropertyName("finciHas")] public DateTime FinciHas { get; set; }
        public string Descripcion => $"Periodo {PerNom} ({FincDes:dd/MM} al {FinciHas:dd/MM})";
    }

    public class AsistenciaGridRow
    {
        public string IdEmpleado { get; set; }
        public string Nombre { get; set; }
        public string Fecha { get; set; }
        public string Entrada { get; set; }
        public string Salida { get; set; }
        public string Origen { get; set; }
        public int IdChecador { get; set; }
    }

    public class AcsEventResponse { [JsonPropertyName("AcsEvent")] public AcsEvent AcsEvent { get; set; } }
    public class AcsEvent
    {
        [JsonPropertyName("InfoList")] public List<EventInfo> InfoList { get; set; }
        [JsonPropertyName("totalMatches")] public int TotalMatches { get; set; }
        [JsonPropertyName("responseStatusStrg")] public string ResponseStatusString { get; set; }
    }
    public class EventInfo
    {
        [JsonPropertyName("time")] public string Time { get; set; }
        [JsonPropertyName("name")] public string Name { get; set; }
        [JsonPropertyName("employeeNoString")] public string EmployeeNoString { get; set; }

        // Esta es la propiedad clave para el filtro
        [JsonPropertyName("minor")] public int Minor { get; set; }
    }
    public class AcsEventRequest { [JsonPropertyName("AcsEventCond")] public AcsEventCond AcsEventCond { get; set; } }

    public class AcsEventCond
    {
        [JsonPropertyName("searchID")] public string SearchID { get; set; } = "1";
        [JsonPropertyName("searchResultPosition")] public int SearchResultPosition { get; set; } = 0;
        [JsonPropertyName("maxResults")] public int MaxResults { get; set; } = 5000;
        [JsonPropertyName("major")] public int Major { get; set; } = 5;

        // Poniendo 0 se pide TODO, pero la clase EventInfo debe tener la propiedad "Minor" para poder filtrar
        [JsonPropertyName("minor")] public int Minor { get; set; } = 0;

        [JsonPropertyName("startTime")] public string StartTime { get; set; }
        [JsonPropertyName("endTime")] public string EndTime { get; set; }
    }
}