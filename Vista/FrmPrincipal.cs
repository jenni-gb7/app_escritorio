using System;
using System.Drawing;
using System.Windows.Forms;
using WinFormsScc.Configuracion;

namespace WinFormsScc.Vista
{
    public class FrmPrincipal : Form
    {
        private Panel panelMenu;
        private Panel panelHeader;
        private Panel panelContenido;
        private Form loginForm; // referencia al formulario de login

        public FrmPrincipal(Form login)
        {
            loginForm = login;
            CrearInterfaz();
        }

        public void CrearInterfaz()
        {
            Text = "Sistema de Cobros Comunitarios";
            WindowState = FormWindowState.Maximized;
            BackColor = Color.Gainsboro;
            StartPosition = FormStartPosition.CenterScreen;

            // HEADER
            panelHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 70,
                BackColor = Color.FromArgb(0, 28, 84)
            };

            Label lblTitulo = new Label
            {
                Text = "Sistema de Cobros Comunitarios",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(500, 18)
            };

            panelHeader.Controls.Add(lblTitulo);

            // MENU
            panelMenu = new Panel
            {
                Dock = DockStyle.Left,
                Width = 280,
                BackColor = Color.FromArgb(0, 28, 84)
            };

            PictureBox foto = new PictureBox
            {
                Size = new Size(80, 80),
                Location = new Point(100, 25),
                BackColor = Color.White
            };

            Label lblUsuario = new Label
            {
                Text = Sesion.UsuarioActual?.Username ?? "Usuario",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(110, 120)
            };

            panelMenu.Controls.Add(foto);
            panelMenu.Controls.Add(lblUsuario);

            // BOTONES
            Button btnDashboard = CrearBoton("Dashboard", 200);
            Button btnRegistrarPago = CrearBoton("Registrar Pago", 270);
            Button btnBalance = CrearBoton("Balance General", 340);
            Button btnHistorial = CrearBoton("Historial de Pagos", 410);
            Button btnConfiguracion = CrearBoton("Configuración", 480);

            btnDashboard.Click += BtnDashboard_Click;
            btnRegistrarPago.Click += BtnRegistrarPago_Click;
            btnBalance.Click += BtnBalance_Click;
            btnHistorial.Click += BtnHistorial_Click;
            btnConfiguracion.Click += BtnConfiguracion_Click;

            panelMenu.Controls.AddRange(new Control[] { btnDashboard, btnRegistrarPago, btnBalance, btnHistorial, btnConfiguracion });

            // BOTON SALIR
            Button btnSalir = new Button
            {
                Text = "Cerrar Sesión",
                Size = new Size(230, 55),
                Location = new Point(25, 650),
                BackColor = Color.FromArgb(239, 79, 61),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11, FontStyle.Bold)
            };

            btnSalir.Click += (s, e) =>
            {
                Sesion.UsuarioActual = null; // limpiar sesión
                this.Hide();
                loginForm.Show(); // usar la instancia recibida
            };

            panelMenu.Controls.Add(btnSalir);

            // PANEL CONTENIDO
            panelContenido = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Gainsboro
            };

            Controls.Add(panelContenido);
            Controls.Add(panelMenu);
            Controls.Add(panelHeader);

            // Pantalla inicial
            AbrirFormulario(new Dashboard());
        }

        private Button CrearBoton(string texto, int y)
        {
            return new Button
            {
                Text = texto,
                Size = new Size(230, 55),
                Location = new Point(25, y),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(0, 35, 110),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11, FontStyle.Bold)
            };
        }

        public void AbrirFormulario(Form formulario)
        {
            panelContenido.Controls.Clear();
            formulario.TopLevel = false;
            formulario.FormBorderStyle = FormBorderStyle.None;
            formulario.Dock = DockStyle.Fill;
            panelContenido.Controls.Add(formulario);
            formulario.Show();
        }

        private void BtnDashboard_Click(object sender, EventArgs e) => AbrirFormulario(new Dashboard());
        private void BtnRegistrarPago_Click(object sender, EventArgs e) => AbrirFormulario(new RegistroPago());
        private void BtnBalance_Click(object sender, EventArgs e) => AbrirFormulario(new BalanceGeneral());
        private void BtnHistorial_Click(object sender, EventArgs e) => AbrirFormulario(new HistorialPagos());
        private void BtnConfiguracion_Click(object sender, EventArgs e) => AbrirFormulario(new Configuracion());
    }
}
