using System;
using System.Drawing;
using System.IO;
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
            Text = "Sistema de Cobros Comunitarios";
            WindowState = FormWindowState.Maximized;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.White;

            Color azul = Color.FromArgb(7, 32, 86);

   

            Panel encabezado = new Panel
            {
                Dock = DockStyle.Top,
                Height = 55,
                BackColor = azul
            };

            Controls.Add(encabezado);

            Label lblTitulo = new Label
            {
                AutoSize = false,
                Dock = DockStyle.Fill,
                Text = "Sistema de Cobros Comunitarios",
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 20, FontStyle.Bold)
            };

            encabezado.Controls.Add(lblTitulo);

       

            Panel footer = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 45,
                BackColor = azul
            };

            Controls.Add(footer);

            Label lblFooter = new Label
            {
                Dock = DockStyle.Fill,
                Text = "© 2026 Desarrollado por Código Élite | Contacto: 9539535376",
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11, FontStyle.Bold)
            };

            footer.Controls.Add(lblFooter);

        

            Panel panelIzq = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White
            };

            Controls.Add(panelIzq);

            Label lblComunidad = new Label
            {
                Text = "Santa Catarina Ixtepeji",
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                ForeColor = azul,
                AutoSize = true,
                Location = new Point(220, 60)
            };

            panelIzq.Controls.Add(lblComunidad);

            PictureBox picLogo = new PictureBox
            {
                Size = new Size(600, 600),
                SizeMode = PictureBoxSizeMode.Zoom
            };

            string rutaLogo = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Recursos",
                "logo.png");

            if (File.Exists(rutaLogo))
            {
                picLogo.Image = Image.FromFile(rutaLogo);
            }
            else
            {
                picLogo.BorderStyle = BorderStyle.FixedSingle;
                MessageBox.Show("No se encontró el logo.\n\n" + rutaLogo);
            }

            panelIzq.Controls.Add(picLogo);

            panelIzq.Resize += (s, e) =>
            {
                lblComunidad.Left = (panelIzq.Width - lblComunidad.Width) / 2;
                lblComunidad.Top = 30;

                picLogo.Left = (panelIzq.Width - picLogo.Width) / 2;
                picLogo.Top = (panelIzq.Height - picLogo.Height) / 2 + 20;
            };

            Panel panelDer = new Panel
            {
                Dock = DockStyle.Right,
                Width = 550,
                BackColor = azul
            };

            Controls.Add(panelDer);

            PictureBox picUsuario = new PictureBox
            {
                Size = new Size(120, 120),
                Location = new Point(215, 80),
                SizeMode = PictureBoxSizeMode.Zoom
            };

            string rutaUsuario = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Recursos",
                "usuariop.jpg");

            try
            {
                using (FileStream fs = new FileStream(rutaUsuario, FileMode.Open, FileAccess.Read))
                {
                    picUsuario.Image = Image.FromStream(fs);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }


            panelDer.Controls.Add(picUsuario);

            Label lblUsuario = new Label
            {
                Text = "Usuario",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 16),
                AutoSize = true,
                Location = new Point(235, 220)
            };

            panelDer.Controls.Add(lblUsuario);

            txtUsuario = new TextBox
            {
                Size = new Size(320, 35),
                Location = new Point(115, 260),
                Font = new Font("Segoe UI", 12)
            };

            panelDer.Controls.Add(txtUsuario);

            Label lblPass = new Label
            {
                Text = "Contraseña",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 16),
                AutoSize = true,
                Location = new Point(205, 330)
            };

            panelDer.Controls.Add(lblPass);

            txtPassword = new TextBox
            {
                Size = new Size(320, 35),
                Location = new Point(115, 370),
                Font = new Font("Segoe UI", 12),
                PasswordChar = '●'
            };

            panelDer.Controls.Add(txtPassword);

            chkMostrar = new CheckBox
            {
                Text = "Mostrar contraseña",
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(115, 415),
                BackColor = Color.Transparent
            };

            chkMostrar.CheckedChanged += (s, e) =>
            {
                txtPassword.PasswordChar = chkMostrar.Checked ? '\0' : '●';
            };

            panelDer.Controls.Add(chkMostrar);

            btnLogin = new Button
            {
                Text = "Iniciar Sesión",
                Size = new Size(320, 55),
                Location = new Point(115, 460),
                BackColor = Color.FromArgb(40, 180, 90),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 15, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat
            };

            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Click += BtnLogin_Click;

            panelDer.Controls.Add(btnLogin);

            panelDer.Resize += (s, e) =>
            {
                int centroX = panelDer.Width / 2;

                picUsuario.Left = centroX - picUsuario.Width / 2;

                lblUsuario.Left = centroX - lblUsuario.Width / 2;

                txtUsuario.Left = centroX - txtUsuario.Width / 2;

                lblPass.Left = centroX - lblPass.Width / 2;

                txtPassword.Left = centroX - txtPassword.Width / 2;

                chkMostrar.Left = centroX - txtPassword.Width / 2;

                btnLogin.Left = centroX - btnLogin.Width / 2;

                int inicioY = (panelDer.Height - 520) / 2;

                picUsuario.Top = inicioY;
                lblUsuario.Top = inicioY + 140;
                txtUsuario.Top = inicioY + 180;
                lblPass.Top = inicioY + 255;
                txtPassword.Top = inicioY + 295;
                chkMostrar.Top = inicioY + 345;
                btnLogin.Top = inicioY + 390;
            };
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            ControladorLogin controlador = new ControladorLogin();

            bool acceso = controlador.IniciarSesion(
                txtUsuario.Text.Trim(),
                txtPassword.Text);

            if (acceso)
            {
                FrmPrincipal principal = new FrmPrincipal(this);
                principal.Show();
                Hide();
            }
            else
            {
                MessageBox.Show(
                    "El usuario o la contraseña no coinciden.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
