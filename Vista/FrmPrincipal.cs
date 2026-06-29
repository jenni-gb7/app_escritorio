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
        private Form loginForm;

        public FrmPrincipal(Form login)
        {
            loginForm = login;

            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.Gainsboro;
            this.StartPosition = FormStartPosition.CenterScreen;

            this.Shown += FrmPrincipal_Shown;
        }

        private void FrmPrincipal_Shown(object sender, EventArgs e)
        {
            CrearInterfaz();
            AbrirFormulario(new Dashboard());
        }

        public void CrearInterfaz()
        {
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

            Button btnDashboard = CrearBoton("Dashboard", 200);
            Button btnRegistrarPago = CrearBoton("Registrar Pago", 270);
            Button btnBalance = CrearBoton("Balance General", 340);
            Button btnHistorial = CrearBoton("Historial de Pagos", 410);
            Button btnConfiguracion = CrearBoton("Configuración", 480);

            // Verificar si es administrador
            bool esAdministrador = Sesion.UsuarioActual != null &&
                                   Sesion.UsuarioActual.Rol.Equals("Administrador", StringComparison.OrdinalIgnoreCase);

            // Solo el administrador verá el botón
            btnConfiguracion.Visible = esAdministrador;

            btnDashboard.Click += (s, e) => AbrirFormulario(new Dashboard());
            btnRegistrarPago.Click += (s, e) => AbrirFormulario(new RegistroPago());
            btnBalance.Click += (s, e) => AbrirFormulario(new BalanceGeneral());
            btnHistorial.Click += (s, e) => AbrirFormulario(new HistorialPagos());

            // Solo el administrador puede abrir Configuración
            btnConfiguracion.Click += (s, e) =>
            {
                if (esAdministrador)
                {
                    AbrirFormulario(new ConfiguracionForm());
                }
            };

            panelMenu.Controls.AddRange(new Control[]
            {
                btnDashboard,
                btnRegistrarPago,
                btnBalance,
                btnHistorial,
                btnConfiguracion
            });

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
                Sesion.UsuarioActual = null;
                this.Hide();
                loginForm.Show();
            };

            panelMenu.Controls.Add(btnSalir);

            panelContenido = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Gainsboro
            };

            Controls.Add(panelContenido);
            Controls.Add(panelMenu);
            Controls.Add(panelHeader);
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
            if (panelContenido == null) return;

            panelContenido.Controls.Clear();

            formulario.TopLevel = false;
            formulario.FormBorderStyle = FormBorderStyle.None;
            formulario.Dock = DockStyle.Fill;

            panelContenido.Controls.Add(formulario);
            formulario.Show();
        }
    }
}