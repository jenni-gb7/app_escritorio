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
            Size = new Size(500, 300);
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
                Location = new Point(180, 50),
                Width = 250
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

            // TextBox Contraseña (oculta caracteres con asteriscos)
            txtPassword = new TextBox
            {
                Location = new Point(180, 100),
                Width = 250,
                PasswordChar = '*' // fuerza a que se vean como asteriscos
            };
            Controls.Add(txtPassword);

            // Checkbox Mostrar contraseña
            chkMostrar = new CheckBox
            {
                Text = "Mostrar contraseña",
                Location = new Point(180, 130),
                AutoSize = true
            };
            chkMostrar.CheckedChanged += (s, e) =>
            {
                if (chkMostrar.Checked)
                    txtPassword.PasswordChar = '\0'; // muestra texto real
                else
                    txtPassword.PasswordChar = '*';  // vuelve a asteriscos
            };
            Controls.Add(chkMostrar);

            // Botón Login
            btnLogin = new Button
            {
                Text = "Iniciar Sesión",
                Location = new Point(180, 180),
                Size = new Size(150, 40),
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
