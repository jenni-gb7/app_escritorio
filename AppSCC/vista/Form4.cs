using System;
using System.Drawing;
using System.Windows.Forms;

namespace AppSCC.vista
{
    public class Form4 : Form
    {
        public Form4()
        {
            this.Load += new EventHandler(Form4_Load);
        }

        private void Form4_Load(object sender, EventArgs e)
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
                Text = "Balance General",
                Font = new Font("Segoe UI", 26, FontStyle.Bold),
                ForeColor = Color.Black,
                AutoSize = true,
                Location = new Point(100, 100) // justo debajo del panel superior
            };
            panelContenido.Controls.Add(tituloPrincipal);

            // --- Panel azul con Total en Caja ---
            Panel panelBalance = new Panel
            {
                Width = 600,
                Height = 100,
                Location = new Point(100, 180),
                BackColor = Color.FromArgb(3, 24, 70)
            };

            Label lblTotalCaja = new Label
            {
                Text = "Total en Caja: $0.0",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(20, 30)
            };
            panelBalance.Controls.Add(lblTotalCaja);

            // Botón Imprimir Reporte
            Button btnImprimir = new Button
            {
                Text = "Imprimir Reporte",
                Width = 200,
                Height = 45,
                Location = new Point(panelBalance.Right + 50, panelBalance.Top + 25),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.Orange,
                FlatStyle = FlatStyle.Flat
            };
            btnImprimir.FlatAppearance.BorderSize = 0;

            // --- Título de desglose ---
            Label lblDesglose = new Label
            {
                Text = "Desglose por Conceptos",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.Black,
                AutoSize = true,
                Location = new Point(100, 300)
            };

            // --- Tabla de conceptos ---
            DataGridView tablaConceptos = new DataGridView
            {
                Location = new Point(100, 340),
                Width = 900,
                Height = 300,
                BackgroundColor = Color.White,
                AllowUserToAddRows = false,
                ReadOnly = true,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
            };

            // Definir columnas
            tablaConceptos.Columns.Add("Concepto", "Concepto");
            tablaConceptos.Columns.Add("Cobros", "Número de Cobros");
            tablaConceptos.Columns.Add("Subtotal", "Subtotal Recaudado");

            // Agregar filas como en tus capturas
            tablaConceptos.Rows.Add("Derecho de Piso (Venta Ambulante)", "0", "$0,00");
            tablaConceptos.Rows.Add("Fiesta Patronal 2026", "0", "$0,00");
            tablaConceptos.Rows.Add("Agua Potable Anual", "0", "$0,00");
            tablaConceptos.Rows.Add("Derecho de Piso (Venta de Temporada o Fiestas Patronales)", "0", "$0,00");
            tablaConceptos.Rows.Add("15 de Septiembre", "0", "$0,00");
            tablaConceptos.Rows.Add("Semana Santa", "0", "$0,00");
            tablaConceptos.Rows.Add("Fiestas Decembrinas y Navidad", "0", "$0,00");
            tablaConceptos.Rows.Add("Recolección de Basura Anual", "0", "$0,00");
            tablaConceptos.Rows.Add("Mantenimiento de Red de Drenaje Anual", "0", "$0,00");

            // Nota al pie
            Label lblNota = new Label
            {
                Text = "Este reporte refleja el total de ingresos netos registrados en el sistema SCC.\nSanta Catarina Ixtepeji, Oaxaca.",
                Font = new Font("Segoe UI", 10, FontStyle.Italic),
                ForeColor = Color.Gray,
                AutoSize = true,
                Location = new Point(100, 660)
            };

            // Agregar controles al panel central
            panelContenido.Controls.Add(panelBalance);
            panelContenido.Controls.Add(btnImprimir);
            panelContenido.Controls.Add(lblDesglose);
            panelContenido.Controls.Add(tablaConceptos);
            panelContenido.Controls.Add(lblNota);



            // Ajustar tamaños de columnas
            tablaConceptos.Columns["Concepto"].Width = 400;   // más grande para mostrar nombres completos
            tablaConceptos.Columns["Cobros"].Width = 150;
            tablaConceptos.Columns["Subtotal"].Width = 200;

            // Opcional: ajustar modo de autoajuste
            tablaConceptos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;


            // Agregar todo al formulario
            this.Controls.Add(panelContenido);
            this.Controls.Add(panelMenu);
            this.Controls.Add(panelSuperior);

            panelSuperior.BringToFront();
        }
    }
}
