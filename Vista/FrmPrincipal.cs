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
            panelHeader = new Panel();
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Height = 70;
            panelHeader.BackColor = Color.FromArgb(0, 28, 84);

            Label lblTitulo = new Label();
            lblTitulo.Text = "Sistema de Cobros Comunitarios";
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(500, 18);

            panelHeader.Controls.Add(lblTitulo);

            // MENU
            panelMenu = new Panel();
            panelMenu.Dock = DockStyle.Left;
            panelMenu.Width = 280;
            panelMenu.BackColor = Color.FromArgb(0, 28, 84);

            PictureBox foto = new PictureBox();
            foto.Size = new Size(80, 80);
            foto.Location = new Point(100, 25);
            foto.BackColor = Color.White;

            Label lblUsuario = new Label();
            lblUsuario.Text = Sesion.UsuarioActual?.Username ?? "Usuario";
            lblUsuario.ForeColor = Color.White;
            lblUsuario.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblUsuario.AutoSize = true;
            lblUsuario.Location = new Point(110, 120);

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
            Button btnSalir = new Button();
            btnSalir.Text = "Cerrar Sesión";
            btnSalir.Size = new Size(230, 55);
            btnSalir.Location = new Point(25, 650);
            btnSalir.BackColor = Color.FromArgb(239, 79, 61);
            btnSalir.ForeColor = Color.White;
            btnSalir.FlatStyle = FlatStyle.Flat;
            btnSalir.Font = new Font("Segoe UI", 11, FontStyle.Bold);

            btnSalir.Click += (s, e) =>
            {
                if (MessageBox.Show("¿Desea cerrar sesión?",
                                    "Confirmación",
                                    MessageBoxButtons.YesNo,
                                    MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    Sesion.UsuarioActual = null; // limpiar sesión
                    this.Hide();
                    loginForm.Show(); // volver al login
                }
            };

            panelMenu.Controls.Add(btnSalir);

            // PANEL CONTENIDO
            panelContenido = new Panel();
            panelContenido.Dock = DockStyle.Fill;
            panelContenido.BackColor = Color.Gainsboro;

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
