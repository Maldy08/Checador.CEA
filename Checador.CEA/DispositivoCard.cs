namespace Checador.CEA
{
    // Control de Usuario personalizado para representar un Reloj Checador
    public class DispositivoCard : UserControl
    {
        private PictureBox _picIcono;
        private Label _lblNombre;
        private Label _lblEstado;
        private Label _lblDetalle;

        public string NombreDispositivo { get; private set; }

        public DispositivoCard(string nombre)
        {
            NombreDispositivo = nombre;
            ConfigurarDiseño();
            ResetearEstado();
        }


        public void PonerYaProcesado(string mensaje, string fecha)
        {
            this.BackColor = Color.FromArgb(220, 255, 220); // Verde muy claro
            _picIcono.BackColor = Color.SeaGreen;           // Verde fuerte
            _lblEstado.Text = "YA PROCESADO";
            _lblEstado.ForeColor = Color.SeaGreen;
            _lblDetalle.Text = fecha; // Ej: "Hace 2 horas" o la fecha exacta

            ToolTip tt = new ToolTip();
            tt.SetToolTip(this, $"Este reloj ya se descargó correctamente.\nDetalle: {mensaje}");
        }

        public void PonerIncompleto(string mensaje, string fecha)
        {
            this.BackColor = Color.FromArgb(255, 245, 230); // Naranja muy claro
            _picIcono.BackColor = Color.Orange;             // Naranja
            _lblEstado.Text = "INCOMPLETO";
            _lblEstado.ForeColor = Color.DarkOrange;
            _lblDetalle.Text = fecha;

            ToolTip tt = new ToolTip();
            tt.SetToolTip(this, $"El último intento falló.\nError: {mensaje}");
        }

        public void PonerSinDatos()
        {
            ResetearEstado(); // Vuelve a blanco/gris
            _lblDetalle.Text = "Sin historial";
        }
        private void ConfigurarDiseño()
        {
            // Configuración del borde y fondo de la tarjeta
            this.Size = new Size(180, 110);
            this.BackColor = Color.White;
            this.BorderStyle = BorderStyle.FixedSingle;
            this.Margin = new Padding(10);
            this.Cursor = Cursors.Hand;

            // 1. Icono (Simulado con un cuadro de color por ahora)
            _picIcono = new PictureBox
            {
                Size = new Size(40, 40),
                Location = new Point(70, 10), // Centrado aprox
                BackColor = Color.LightGray, // Color base
                SizeMode = PictureBoxSizeMode.StretchImage
            };

            // 2. Nombre del Dispositivo
            _lblNombre = new Label
            {
                Text = NombreDispositivo,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(0, 55),
                Size = new Size(180, 20)
            };

            // 3. Estado (Texto)
            _lblEstado = new Label
            {
                Text = "Pendiente",
                Font = new Font("Segoe UI", 9, FontStyle.Regular),
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.Gray,
                Location = new Point(0, 75),
                Size = new Size(180, 15)
            };

            // 4. Detalle (Conteo de registros)
            _lblDetalle = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 8, FontStyle.Italic),
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.DarkGray,
                Location = new Point(0, 90),
                Size = new Size(180, 15)
            };

            this.Controls.Add(_picIcono);
            this.Controls.Add(_lblNombre);
            this.Controls.Add(_lblEstado);
            this.Controls.Add(_lblDetalle);
        }

        // --- MÉTODOS PÚBLICOS PARA CAMBIAR LA APARIENCIA ---

        public void ResetearEstado()
        {
            this.BackColor = Color.White;
            _picIcono.BackColor = Color.LightGray;
            _lblEstado.Text = "Pendiente";
            _lblEstado.ForeColor = Color.Gray;
            _lblDetalle.Text = "";
        }

        public void PonerCargando()
        {
            this.BackColor = Color.LightYellow; // Fondo amarillo suave
            _picIcono.BackColor = Color.Gold;   // Icono amarillo
            _lblEstado.Text = "Consultando...";
            _lblEstado.ForeColor = Color.Goldenrod;
        }

        public void PonerExito(int registros)
        {
            this.BackColor = Color.Honeydew;    // Fondo verde suave
            _picIcono.BackColor = Color.LimeGreen; // Icono verde
            _lblEstado.Text = "Completado";
            _lblEstado.ForeColor = Color.DarkGreen;
            _lblDetalle.Text = $"{registros} registros";
        }

        public void PonerError(string mensajeCorto)
        {
            this.BackColor = Color.MistyRose;   // Fondo rojo suave
            _picIcono.BackColor = Color.Red;    // Icono rojo
            _lblEstado.Text = "Error";
            _lblEstado.ForeColor = Color.Red;
            _lblDetalle.Text = "Ver log";

            // Tooltip para ver el error al pasar el mouse
            ToolTip tt = new ToolTip();
            tt.SetToolTip(this, mensajeCorto);
        }
    }
}