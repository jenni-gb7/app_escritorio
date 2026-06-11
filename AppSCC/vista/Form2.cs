using System;
using System.Drawing;
using System.Windows.Forms;

namespace AppSCC.vista
{
    public class Form2 : Form
    {
        public Form2()
        {
            this.Load += new EventHandler(Form2_Load);
        }

        private void Form2_Load(object sender, EventArgs e)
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

         
            Panel panelMenu = new Panel
            {
                Dock = DockStyle.Left,
                Width = 250,
                BackColor = Color.FromArgb(3, 24, 70)
            };

            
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
              


                btn.Click += (s, ev) =>
                {
                    if (texto == "Registrar Pago")
                    {
                        Form3 f3 = new Form3(); 
                        f3.Show();
                    }
                    else if (texto == "Balance General")
                    {
                        Form4 f4= new Form4(); 
                        f4.Show();
                    }
                    else if (texto == "Historial de Pagos")
                    {
                        Form5 f5 = new Form5(); 
                        f5.Show();
                    }
                  
                    else if (texto == "Dashboard")
                    {
                        MessageBox.Show("principal");
                    }
                };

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

            
            Panel panelContenido = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White
            };

           
            Label tituloPrincipal = new Label
            {
                Text = "Estado de Pagos Comunitarios",
                Font = new Font("Segoe UI", 26, FontStyle.Bold),
                ForeColor = Color.Black,
                AutoSize = true,
                Location = new Point(100, 100) 
            };
            panelContenido.Controls.Add(tituloPrincipal);

          
     
            this.Controls.Add(panelContenido);
            this.Controls.Add(panelMenu);
            this.Controls.Add(panelSuperior);

            panelSuperior.BringToFront();
        }
    }
}
