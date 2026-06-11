using System;
using System.Drawing;
using System.Windows.Forms;

namespace AppSCC.vista
{
    public class Form6 : Form
    {
        public Form6()
        {
            this.Load += new EventHandler(Form6_Load);
        }

        private void Form6_Load(object sender, EventArgs e)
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
                Text = "Registrar Pago",
                Font = new Font("Segoe UI", 26, FontStyle.Bold),
                ForeColor = Color.Black,
                AutoSize = true,
                Location = new Point(100, 100) // justo debajo del panel superior
            };
            panelContenido.Controls.Add(tituloPrincipal);

            // --- Etiqueta azul de tipo de pago ---
            Label lblTipoPago = new Label
            {
                Text = "IMPUESTO",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.MediumBlue,
                AutoSize = true,
                Location = new Point(900, 100),
                Padding = new Padding(10)
            };
            panelContenido.Controls.Add(lblTipoPago);

            // --- Nombre del Ciudadano ---
            Label lblCiudadano = new Label
            {
                Text = "Nombre del Ciudadano:",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.Black,
                AutoSize = true,
                Location = new Point(100, 180)
            };
            TextBox txtCiudadano = new TextBox
            {
                Text = "VENDEDOR AMBULANTE / FORÁNEO",
                Location = new Point(350, 175),
                Width = 400,
                Font = new Font("Segoe UI", 12),
                ReadOnly = true
            };
            panelContenido.Controls.Add(lblCiudadano);
            panelContenido.Controls.Add(txtCiudadano);

            // --- Nombre del Vendedor / Empresa ---
            Label lblVendedor = new Label
            {
                Text = "Nombre del Vendedor / Empresa Externa:",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.Black,
                AutoSize = true,
                Location = new Point(100, 230)
            };
            TextBox txtVendedor = new TextBox
            {
                PlaceholderText = "Ingrese el nombre completo del contribuyente",
                Location = new Point(450, 225),
                Width = 400,
                Font = new Font("Segoe UI", 12)
            };
            panelContenido.Controls.Add(lblVendedor);
            panelContenido.Controls.Add(txtVendedor);

            // --- Concepto de Cobro ---
            Label lblConcepto = new Label
            {
                Text = "Concepto de Cobro:",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.Black,
                AutoSize = true,
                Location = new Point(100, 280)
            };
            ComboBox comboConcepto = new ComboBox
            {
                Location = new Point(300, 275),
                Width = 300,
                Font = new Font("Segoe UI", 12),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            comboConcepto.Items.Add("Seleccione concepto...");
            comboConcepto.SelectedIndex = 0;
            panelContenido.Controls.Add(lblConcepto);
            panelContenido.Controls.Add(comboConcepto);

            // --- Monto de Concepto ---
            Label lblMonto = new Label
            {
                Text = "Monto de Concepto:",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.Black,
                AutoSize = true,
                Location = new Point(100, 330)
            };
            ComboBox comboMonto = new ComboBox
            {
                Location = new Point(300, 325),
                Width = 300,
                Font = new Font("Segoe UI", 12),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            comboMonto.Items.Add("Primero seleccione un concepto");
            comboMonto.SelectedIndex = 0;
            panelContenido.Controls.Add(lblMonto);
            panelContenido.Controls.Add(comboMonto);

            // --- Total a Confirmar ---
            Label lblTotal = new Label
            {
                Text = "Total a Confirmar ($):",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.Black,
                AutoSize = true,
                Location = new Point(100, 380)
            };
            TextBox txtTotal = new TextBox
            {
                Location = new Point(300, 375),
                Width = 200,
                Font = new Font("Segoe UI", 12)
            };
            panelContenido.Controls.Add(lblTotal);
            panelContenido.Controls.Add(txtTotal);

            // --- Botón Confirmar Registro ---
            Button btnConfirmar = new Button
            {
                Text = "✔ Confirmar Registro",
                Width = 250,
                Height = 50,
                Location = new Point(100, 450),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.MediumBlue,
                FlatStyle = FlatStyle.Flat
            };
            btnConfirmar.FlatAppearance.BorderSize = 0;
            panelContenido.Controls.Add(btnConfirmar);

            // --- Botón Regresar ---
            Button btnRegresar = new Button
            {
                Text = "← Regresar",
                Width = 200,
                Height = 45,
                Location = new Point(370, 450), // al lado del botón Confirmar
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.Gray,
                FlatStyle = FlatStyle.Flat
            };

            // --- Botón Regresar ---
            Button btnRegresar = new Button
            {
                Text = "← Regresar",
                Width = 200,
                Height = 45,
                Location = new Point(370, 450), // al lado del botón Confirmar
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.Gray,
                FlatStyle = FlatStyle.Flat
            };

            panelContenido.Controls.Add(btnRegresar);




            // Agregar todo al formulario
            this.Controls.Add(panelContenido);
            this.Controls.Add(panelMenu);
            this.Controls.Add(panelSuperior);

            panelSuperior.BringToFront();
        }
    }
}
