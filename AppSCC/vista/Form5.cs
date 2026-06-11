using System;
using System.Drawing;
using System.Windows.Forms;

namespace AppSCC.vista
{
    public class Form5 : Form
    {
        public Form5()
        {
            this.Load += new EventHandler(Form5_Load);
        }

        private void Form5_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.White;

            // Panel superior (título general del sistema)
            Panel panelSuperior = new Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
                BackColor = Color.FromArgb(3, 24, 70)
            };

            Label tituloSistema = new Label
            {
                Text = "Sistema de Cobros Comunitarios",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 28, FontStyle.Bold),
                ForeColor = Color.White
            };
            panelSuperior.Controls.Add(tituloSistema);

            // Panel lateral (menú)
            Panel panelMenu = new Panel
            {
                Dock = DockStyle.Left,
                Width = 250,
                BackColor = Color.FromArgb(3, 24, 70)
            };

            // Icono y nombre de usuario
            PictureBox iconoUsuario = new PictureBox
            {
                Width = 60,
                Height = 60,
                Location = new Point(95, 120),
                BackColor = Color.White,
                SizeMode = PictureBoxSizeMode.StretchImage
            };
            Label nombreUsuario = new Label
            {
                Text = "Juanb",
                Location = new Point(95, 190),
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true
            };
            panelMenu.Controls.Add(iconoUsuario);
            panelMenu.Controls.Add(nombreUsuario);

            // Botones debajo del usuario
            string[] opciones = { "Dashboard", "Registrar Pago", "Balance General", "Historial de Pagos", "Configuración" };
            int y = 260;
            foreach (string texto in opciones)
            {
                Button btn = new Button
                {
                    Text = texto,
                    Width = 200,
                    Height = 45,
                    Location = new Point(25, y),
                    Font = new Font("Segoe UI", 12, FontStyle.Bold),
                    ForeColor = Color.White,
                    BackColor = Color.MediumBlue,
                    FlatStyle = FlatStyle.Flat
                };
                btn.FlatAppearance.BorderSize = 0;
                panelMenu.Controls.Add(btn);
                y += 60;
            }

            Button cerrarSesion = new Button
            {
                Text = "Cerrar Sesión",
                Width = 200,
                Height = 45,
                Location = new Point(25, panelMenu.Height - 70),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.Red,
                FlatStyle = FlatStyle.Flat,
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left
            };
            cerrarSesion.FlatAppearance.BorderSize = 0;
            panelMenu.Controls.Add(cerrarSesion);

            // Panel central (contenido)
            Panel panelContenido = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White
            };

            // --- Título grande debajo del panel superior ---
            Label tituloPrincipal = new Label
            {
                Text = "Historial de Pagos",
                Font = new Font("Segoe UI", 26, FontStyle.Bold),
                ForeColor = Color.Black,
                AutoSize = true,
                Location = new Point(100, 100) // justo debajo del panel superior
            };
            panelContenido.Controls.Add(tituloPrincipal);

            // --- ComboBox de conceptos ---
            Label lblConceptos = new Label
            {
                Text = "Conceptos:",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.Black,
                AutoSize = true,
                Location = new Point(100, 160)
            };
            ComboBox comboConceptos = new ComboBox
            {
                Location = new Point(200, 155),
                Width = 200,
                Font = new Font("Segoe UI", 12),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            comboConceptos.Items.Add("Todos los Conceptos");
            comboConceptos.SelectedIndex = 0;

            // --- Buscador de ciudadano ---
            Label lblBuscar = new Label
            {
                Text = "Buscar Ciudadano:",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.Black,
                AutoSize = true,
                Location = new Point(450, 160)
            };
            TextBox txtBuscar = new TextBox
            {
                Location = new Point(620, 155),
                Width = 200,
                Font = new Font("Segoe UI", 12),
                PlaceholderText = "Nombre..."
            };
            Button btnBuscar = new Button
            {
                Text = "🔍",
                Location = new Point(830, 155),
                Width = 40,
                Height = 30,
                Font = new Font("Segoe UI", 12),
                BackColor = Color.LightGray,
                FlatStyle = FlatStyle.Flat
            };
            btnBuscar.FlatAppearance.BorderSize = 0;

            // --- Tabla de historial ---
            DataGridView tablaHistorial = new DataGridView
            {
                Location = new Point(100, 220),
                Width = 900,
                Height = 400,
                BackgroundColor = Color.White,
                AllowUserToAddRows = false,
                ReadOnly = true,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
            };

            // Definir columnas
            tablaHistorial.Columns.Add("Concepto", "CONCEPTO");
            tablaHistorial.Columns.Add("Nombre", "NOMBRE");
            tablaHistorial.Columns.Add("Cantidad", "CANTIDAD");
            tablaHistorial.Columns.Add("Fecha", "FECHA");
            tablaHistorial.Columns.Add("Accion", "ACCIÓN");

            // Ajustar tamaños de columnas
            tablaHistorial.Columns["Concepto"].Width = 250;
            tablaHistorial.Columns["Nombre"].Width = 200;
            tablaHistorial.Columns["Cantidad"].Width = 150;
            tablaHistorial.Columns["Fecha"].Width = 150;
            tablaHistorial.Columns["Accion"].Width = 150;

            // Mensaje inicial sin registros
            tablaHistorial.Rows.Add("No se encontraron registros de pago", "", "", "", "");

            // Agregar controles al panel central
            panelContenido.Controls.Add(lblConceptos);
            panelContenido.Controls.Add(comboConceptos);
            panelContenido.Controls.Add(lblBuscar);
            panelContenido.Controls.Add(txtBuscar);
            panelContenido.Controls.Add(btnBuscar);
            panelContenido.Controls.Add(tablaHistorial);


            // Agregar todo al formulario
            this.Controls.Add(panelContenido);
            this.Controls.Add(panelMenu);
            this.Controls.Add(panelSuperior);

            panelSuperior.BringToFront();
        }
    }
}
