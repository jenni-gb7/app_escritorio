using System;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsScc.Vista
{
    public partial class Configuracion : Form
    {
        public Configuracion()
        {
            
            this.Load += Configuracion_Load;
        }

        private void Configuracion_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.White;

            // Panel central (contenido principal)
            Panel panelContenido = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White
            };

            // Título dentro del panel blanco
            Label tituloSistema = new Label
            {
                Text = "Configuración",
                Location = new Point(100, 40),
                Font = new Font("Segoe UI", 26, FontStyle.Bold),
                ForeColor = Color.Black,
                AutoSize = true
            };
            panelContenido.Controls.Add(tituloSistema);

            // Sección Gestión de Cuotas
            Label lblCuotas = new Label
            {
                Text = "Gestión de Cuotas (Precios)",
                Location = new Point(100, 100),
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.Black,
                AutoSize = true
            };
            panelContenido.Controls.Add(lblCuotas);

            DataGridView dgvCuotas = new DataGridView
            {
                Location = new Point(100, 140),
                Width = 800,
                Height = 250,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White
            };

            dgvCuotas.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            dgvCuotas.DefaultCellStyle.Font = new Font("Segoe UI", 11, FontStyle.Regular);

            dgvCuotas.Columns.Add("Festividad", "FESTIVIDAD");
            dgvCuotas.Columns.Add("CuotaNormal", "CUOTA NORMAL");
            dgvCuotas.Columns.Add("CuotaRetardo", "CUOTA RETARDO");

            DataGridViewButtonColumn colAccion = new DataGridViewButtonColumn
            {
                HeaderText = "ACCIÓN",
                Text = "Editar",
                UseColumnTextForButtonValue = true
            };
            dgvCuotas.Columns.Add(colAccion);

            // No se agregan filas, solo títulos
            panelContenido.Controls.Add(dgvCuotas);

            // Sección Datos de la Comunidad
            Label lblDatos = new Label
            {
                Text = "Datos de la Comunidad",
                Location = new Point(100, 420),
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.Black,
                AutoSize = true
            };
            panelContenido.Controls.Add(lblDatos);

            Label lblMunicipio = new Label
            {
                Text = "MUNICIPIO\nSanta Catarina Ixtepeji",
                Location = new Point(100, 460),
                Font = new Font("Segoe UI", 12, FontStyle.Regular),
                ForeColor = Color.Black,
                AutoSize = true
            };

            Label lblEstado = new Label
            {
                Text = "ESTADO\nOaxaca, México",
                Location = new Point(100, 510),
                Font = new Font("Segoe UI", 12, FontStyle.Regular),
                ForeColor = Color.Black,
                AutoSize = true
            };

            Label lblPeriodo = new Label
            {
                Text = "Periodo de administración 2026–2029",
                Location = new Point(100, 560),
                Font = new Font("Segoe UI", 12, FontStyle.Regular),
                ForeColor = Color.Black,
                AutoSize = true
            };

            panelContenido.Controls.Add(lblMunicipio);
            panelContenido.Controls.Add(lblEstado);
            panelContenido.Controls.Add(lblPeriodo);

            // Logo a la derecha
            PictureBox logo = new PictureBox
            {
                Width = 120,
                Height = 120,
                Location = new Point(600, 460),
                BackColor = Color.LightGray,
                SizeMode = PictureBoxSizeMode.StretchImage
            };
            // logo.Image = Image.FromFile("ruta_logo.png"); // tu logo real
            panelContenido.Controls.Add(logo);

            // Agregar todo al formulario
            this.Controls.Add(panelContenido);
        }
    }
}
