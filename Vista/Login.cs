using System;
using System.Drawing;
using System.Windows.Forms;
using WinFormsScc.Controlador;
using WinFormsScc.Vista;

namespace WinFormsScc
{
    public class Login : Form
    {
        private TextBox txtUsuario;
        private TextBox txtPassword;
        private Button btnLogin;
        private CheckBox chkMostrar;

        public Login()
        {
            CrearInterfaz();
        }

        private void CrearInterfaz()
        {
            Text = "Sistema de Cobros Comunitarios - Login";
            Size = new Size(900, 500);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.White;

            // Panel superior azul (encabezado con título centrado)
            Panel panelTop = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = Color.FromArgb(0, 51, 102)
            };
            Label lblHeader = new Label
            {
                Text = "Sistema de Cobros Comunitarios",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.White
            };
            panelTop.Controls.Add(lblHeader);
            Controls.Add(panelTop);

            // Panel derecho azul (ocupa la mitad de la ventana)
            Panel panelRight = new Panel
            {
                Dock = DockStyle.Right,
                Width = this.Width / 2,
                BackColor = Color.FromArgb(0, 51, 102)
            };
            Controls.Add(panelRight);

            // Panel interno para centrar el formulario dentro del panel azul
            Panel panelForm = new Panel
            {
                Size = new Size(300, 250),
                BackColor = Color.Transparent
            };
            // Centrado dinámico
            panelForm.Location = new Point(
                (panelRight.Width - panelForm.Width) / 2,
                (panelRight.Height - panelForm.Height) / 2
            );
            panelRight.Controls.Add(panelForm);

            // Label Usuario
            Label lblUsuario = new Label
            {
                Text = "Usuario:",
                Location = new Point(20, 30),
                AutoSize = true,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.White
            };
            panelForm.Controls.Add(lblUsuario);

            // TextBox Usuario
            txtUsuario = new TextBox
            {
                Location = new Point(120, 30),
                Width = 150
            };
            panelForm.Controls.Add(txtUsuario);

            // Label Contraseña
            Label lblPassword = new Label
            {
                Text = "Contraseña:",
                Location = new Point(20, 80),
                AutoSize = true,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.White
            };
            panelForm.Controls.Add(lblPassword);

            // TextBox Contraseña
            txtPassword = new TextBox
            {
                Location = new Point(120, 80),
                Width = 150,
                PasswordChar = '*'
            };
            panelForm.Controls.Add(txtPassword);

            // Checkbox Mostrar contraseña
            chkMostrar = new CheckBox
            {
                Text = "Mostrar contraseña",
                Location = new Point(120, 110),
                AutoSize = true,
                ForeColor = Color.White
            };
            chkMostrar.CheckedChanged += (s, e) =>
            {
                txtPassword.PasswordChar = chkMostrar.Checked ? '\0' : '*';
            };
            panelForm.Controls.Add(chkMostrar);

            // Botón Login
            btnLogin = new Button
            {
                Text = "Iniciar Sesión",
                Location = new Point(120, 150),
                Size = new Size(150, 40),
                BackColor = Color.FromArgb(0, 120, 0),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnLogin.Click += BtnLogin_Click;
            panelForm.Controls.Add(btnLogin);

            // Footer
            Label lblFooter = new Label
            {
                Text = "© 2026 Desarrollado por Código Élite | Contacto: 9539535376",
                Dock = DockStyle.Bottom,
                Height = 30,
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.Gray
            };
            Controls.Add(lblFooter);

            // Ajustar centrado al redimensionar
            panelRight.Resize += (s, e) =>
            {
                panelForm.Location = new Point(
                    (panelRight.Width - panelForm.Width) / 2,
                    (panelRight.Height - panelForm.Height) / 2
                );
            };
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            ControladorLogin controlador = new ControladorLogin();
            bool acceso = controlador.IniciarSesion(txtUsuario.Text, txtPassword.Text);

            if (acceso)
            {
                FrmPrincipal principal = new FrmPrincipal(this);
                principal.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("El usuario o la contraseña no coinciden",
                                "Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }
    }
}
