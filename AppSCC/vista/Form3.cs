using System;
using System.Drawing;
using System.Windows.Forms;

namespace AppSCC.vista
{
    public class Form3 : Form
    {
        public Form3()
        {
            this.Load += new EventHandler(Form3_Load);
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.White;

            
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
                Text = "Registrar nuevo pago",
                Font = new Font("Segoe UI", 26, FontStyle.Bold),
                ForeColor = Color.Black,
                AutoSize = true,
                Location = new Point(100, 100) // justo debajo del panel superior
            };
            panelContenido.Controls.Add(tituloPrincipal);

            // --- Tarjeta: Impuestos ---
            Panel cardImpuestos = new Panel
            {
                Width = 300,
                Location = new Point(900, 180), // derecha
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink
            };
            Label tituloImpuestos = new Label
            {
                Text = "Impuestos",
                Location = new Point(20, 20),
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.Red,
                AutoSize = true
            };
            Label descImpuestos = new Label
            {
                Text = "Derechos de piso, venta ambulante y contribuciones obligatorias fijas.",
                Location = new Point(20, 60),
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                ForeColor = Color.Black,
                MaximumSize = new Size(260, 0), // ajusta ancho, alto dinámico
                AutoSize = true
            };
            cardImpuestos.Controls.Add(tituloImpuestos);
            cardImpuestos.Controls.Add(descImpuestos);

            // --- Tarjeta: Cooperaciones ---
            Panel cardCooperaciones = new Panel
            {
                Width = 300,
                Location = new Point(550, 180), // centro
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink
            };
            Label tituloCooperaciones = new Label
            {
                Text = "Cooperaciones",
                Location = new Point(20, 20),
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.Blue,
                AutoSize = true
            };
            Label descCooperaciones = new Label
            {
                Text = "Festividades patronales, eventos comunitarios y tequios de Ixtepeji.",
                Location = new Point(20, 60),
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                ForeColor = Color.Black,
                MaximumSize = new Size(260, 0),
                AutoSize = true
            };
            cardCooperaciones.Controls.Add(tituloCooperaciones);
            cardCooperaciones.Controls.Add(descCooperaciones);

            // --- Tarjeta: Servicios ---
            Panel cardServicios = new Panel
            {
                Width = 300,
                Location = new Point(200, 180), // izquierda
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink
            };
            Label tituloServicios = new Label
            {
                Text = "Servicios",
                Location = new Point(20, 20),
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.Green,
                AutoSize = true
            };
            Label descServicios = new Label
            {
                Text = "Pagos y derechos de agua potable, drenaje, limpia y servicios públicos.",
                Location = new Point(20, 60),
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                ForeColor = Color.Black,
                MaximumSize = new Size(260, 0),
                AutoSize = true
            };
            cardServicios.Controls.Add(tituloServicios);
            cardServicios.Controls.Add(descServicios);

            // Agregar las tarjetas al panel central
            panelContenido.Controls.Add(cardImpuestos);
            panelContenido.Controls.Add(cardCooperaciones);
            panelContenido.Controls.Add(cardServicios);


            // Agregar todo al formulario
            this.Controls.Add(panelContenido);
            this.Controls.Add(panelMenu);
            this.Controls.Add(panelSuperior);

            panelSuperior.BringToFront();
        }
    }
}
