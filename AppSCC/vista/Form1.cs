using AppSCC.controlador;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace AppSCC.vista
{
    public partial class Form1 : Form
    {
        private UsuarioControlador controller = new UsuarioControlador();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;

            // Panel3 (título) arriba
            panel3.Dock = DockStyle.Top;
            panel3.Height = 80;

            // Label3 dentro del panel3
            label3.AutoSize = false;
            label3.Dock = DockStyle.Fill;
            label3.TextAlign = ContentAlignment.MiddleCenter;
            label3.Font = new Font("Segoe UI", 28, FontStyle.Bold);
            label3.ForeColor = Color.White;

            // Panel contenedor (ocupa todo menos el top)
            Panel panelContenido = new Panel();
            panelContenido.Dock = DockStyle.Fill;

            // Panel1 a la derecha (login)
            panel1.Dock = DockStyle.Right;
            panel1.Width = 800;

            // Agregar panel1 dentro del contenedor
            panelContenido.Controls.Add(panel1);

            // Agregar contenedor y luego el título
            this.Controls.Add(panelContenido);
            this.Controls.Add(panel3);

            // Asegurar que el título esté encima
            panel3.BringToFront();


            // PictureBox (logo)
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.Size = new Size(500, 500);

            pictureBox2.Location = new Point(
                (this.ClientSize.Width - panel1.Width - pictureBox2.Width) / 2,
                (this.ClientSize.Height - pictureBox2.Height) / 2
            );

            // Panel2 centrado dentro de panel1 (login)
            panel2.Dock = DockStyle.None;
            panel2.Location = new Point(
                (panel1.Width - panel2.Width) / 2,
                (panel1.Height - panel2.Height) / 3
            );
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel1_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint_2(object sender, PaintEventArgs e)
        {

        }

        private void txtUsuario_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsuario.Text))
                txtUsuario.BackColor = Color.LightCoral;
            else
                txtUsuario.BackColor = Color.White;
        }

        private void txtContraseña_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtContraseña.Text))
                txtContraseña.BackColor = Color.LightCoral;
            else
                txtContraseña.BackColor = Color.White;
        }

        //Validación de Login
        private void button1_Click(object sender, EventArgs e)
        {
            if (controller.Login(txtUsuario.Text, txtContraseña.Text))
            {
                Form2 ventana = new Form2();
                ventana.Show();
                
            }
            else
            {
                MessageBox.Show("Usuario o contraseña incorrectos");
            }
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }
    }
}
