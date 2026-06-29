using System;
using System.Drawing;
using System.Windows.Forms;
using System.Drawing.Drawing2D;

namespace WinFormsScc.Vista
{
    public class RegistroPago : Form
    {
        public RegistroPago()
        {
            this.Load += new EventHandler(RegistroPago_Load);

        }

        private void RegistroPago_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.White;

            // Panel central
            Panel panelContenido = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White
            };

            // Título principal
            Label tituloPrincipal = new Label
            {
                Text = "Registrar Nuevo Pago",
                Font = new Font("Segoe UI", 26, FontStyle.Bold),
                ForeColor = Color.Black,
                AutoSize = true,
                Location = new Point(100, 40)
            };
            panelContenido.Controls.Add(tituloPrincipal);

            // Subtítulo
            Label subtitulo = new Label
            {
                Text = "Seleccione el tipo de concepto que desea cobrar en la ventanilla de la comunidad.",
                Font = new Font("Segoe UI", 12, FontStyle.Regular),
                ForeColor = Color.Gray,
                AutoSize = true,
                Location = new Point(100, 90)
            };
            panelContenido.Controls.Add(subtitulo);

            // Tarjeta Servicios
            Button cardServicios = CrearCard(
                "Servicios",
                "Pagos y derechos de agua potable, drenaje, limpia y servicios públicos.",
                Color.Green,
                new Point(200, 160),
                SystemIcons.Information.ToBitmap());

            // Tarjeta Cooperaciones
            Button cardCooperaciones = CrearCard(
                "Cooperaciones",
                "Festividades patronales, eventos comunitarios y tequios de Ixtepeji.",
                Color.Blue,
                new Point(550, 160),
                SystemIcons.Question.ToBitmap());

            // Tarjeta Impuestos
            Button cardImpuestos = CrearCard(
                "Impuestos",
                "Derechos de piso, venta ambulante y contribuciones obligatorias fijas.",
                Color.Red,
                new Point(900, 160),
                SystemIcons.Warning.ToBitmap());

            panelContenido.Controls.Add(cardServicios);
            panelContenido.Controls.Add(cardCooperaciones);
            panelContenido.Controls.Add(cardImpuestos);

            this.Controls.Add(panelContenido);
        }

        private Button CrearCard(
            string titulo,
            string descripcion,
            Color colorTitulo,
            Point ubicacion,
            Image icono)
        {
            Button card = new Button
            {
                Width = 330,
                Height = 360,
                Location = ubicacion,
                BackColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Text = ""
            };

            card.FlatAppearance.BorderColor = Color.Gainsboro;
            card.FlatAppearance.BorderSize = 1;
            RedondearControl(card, 25);

            PictureBox pic = new PictureBox
            {
                Image = icono,
                Width = 65,
                Height = 65,
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Transparent,
                Location = new Point((card.Width - 65) / 2, 40)
            };

            Label lblTitulo = new Label
            {
                Text = titulo,
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                Width = card.Width,
                Height = 40,
                Location = new Point(0, 125),
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.FromArgb(40, 40, 40),
                BackColor = Color.Transparent
            };

            Label lblDescripcion = new Label
            {
                Text = descripcion,
                Font = new Font("Segoe UI", 11),
                Width = 270,
                Height = 80,
                Location = new Point(30, 180),
                TextAlign = ContentAlignment.TopCenter,
                ForeColor = Color.DimGray,
                BackColor = Color.Transparent
            };

            card.Controls.Add(pic);
            card.Controls.Add(lblTitulo);
            card.Controls.Add(lblDescripcion);

            // Eventos de clic

            if (titulo == "Servicios")
            {
                card.Click += CardServicios_Click;
                pic.Click += CardServicios_Click;
                lblTitulo.Click += CardServicios_Click;
                lblDescripcion.Click += CardServicios_Click;
            }
            else if (titulo == "Cooperaciones")
            {
                card.Click += CardCooperaciones_Click;
                pic.Click += CardCooperaciones_Click;
                lblTitulo.Click += CardCooperaciones_Click;
                lblDescripcion.Click += CardCooperaciones_Click;
            }
            else if (titulo == "Impuestos")
            {
                card.Click += CardImpuestos_Click;
                pic.Click += CardImpuestos_Click;
                lblTitulo.Click += CardImpuestos_Click;
                lblDescripcion.Click += CardImpuestos_Click;
            }

            return card;
        }


        private void CardServicios_Click(object sender, EventArgs e)
        {
            FrmPrincipal principal = this.ParentForm as FrmPrincipal;

            if (principal != null)
            {
                principal.AbrirFormulario(new Servicios());
            }
        }

        private void CardCooperaciones_Click(object sender, EventArgs e)
        {
            FrmPrincipal principal = this.ParentForm as FrmPrincipal;

            if (principal != null)
            {
                principal.AbrirFormulario(new Cooperacion());
            }
        }

        private void CardImpuestos_Click(object sender, EventArgs e)
        {
            FrmPrincipal principal = this.ParentForm as FrmPrincipal;

            if (principal != null)
            {
                principal.AbrirFormulario(new Impuesto());
            }
        }

        private void RedondearControl(Control control, int radio)
        {
            GraphicsPath ruta = new GraphicsPath();

            ruta.AddArc(0, 0, radio, radio, 180, 90);
            ruta.AddArc(control.Width - radio, 0, radio, radio, 270, 90);
            ruta.AddArc(control.Width - radio, control.Height - radio, radio, radio, 0, 90);
            ruta.AddArc(0, control.Height - radio, radio, radio, 90, 90);
            ruta.CloseFigure();

            control.Region = new Region(ruta);
        }


    }
}