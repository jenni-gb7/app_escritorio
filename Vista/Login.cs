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

        public Login()
        {
            CrearInterfaz();
        }

        private void CrearInterfaz()
        {
            Text = "Sistema de Cobros Comunitarios - Login";
            Size = new Size(400, 300);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.White;

            // Label Usuario
            Label lblUsuario = new Label
            {
                Text = "Usuario:",
                Location = new Point(50, 50),
                AutoSize = true,
                Font = new Font("Segoe UI", 12, FontStyle.Bold)
            };
            Controls.Add(lblUsuario);

            // TextBox Usuario
            txtUsuario = new TextBox
            {
                Location = new Point(150, 50),
                Width = 180
            };
            Controls.Add(txtUsuario);

            // Label Contraseña
            Label lblPassword = new Label
            {
                Text = "Contraseña:",
                Location = new Point(50, 100),
                AutoSize = true,
                Font = new Font("Segoe UI", 12, FontStyle.Bold)
            };
            Controls.Add(lblPassword);

            // TextBox Contraseña
            txtPassword = new TextBox
            {
                Location = new Point(150, 100),
                Width = 180,
                UseSystemPasswordChar = true
            };
            Controls.Add(txtPassword);

            // Botón Login
            btnLogin = new Button
            {
                Text = "Iniciar Sesión",
                Location = new Point(150, 160),
                Size = new Size(120, 40),
                BackColor = Color.FromArgb(0, 120, 0),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnLogin.Click += BtnLogin_Click;
            Controls.Add(btnLogin);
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
