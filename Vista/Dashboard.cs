using System;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsScc.Vista
{
    public class Dashboard : Form
    {
        private FlowLayoutPanel panelTarjetas;

        public Dashboard()
        {
            Inicializar();
        }

        private void Inicializar()
        {
            BackColor = Color.Gainsboro;
            Dock = DockStyle.Fill;

            Label titulo = new Label();
            titulo.Text = "Estado de Pagos Comunitarios";
            titulo.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            titulo.AutoSize = true;
            titulo.Location = new Point(20, 20);

            Controls.Add(titulo);

            panelTarjetas = new FlowLayoutPanel();
            panelTarjetas.Location = new Point(20, 80);
            panelTarjetas.Size = new Size(1500, 800);
            panelTarjetas.AutoScroll = true;
            panelTarjetas.WrapContents = true;

            Controls.Add(panelTarjetas);

            CrearTarjetas();
        }

        private void CrearTarjetas()
        {
            AgregarTarjeta("Derecho de Piso (Venta Ambulante)");
            AgregarTarjeta("Fiesta Patronal 2026");
            AgregarTarjeta("Agua Potable Anual");
            AgregarTarjeta("Derecho de Piso (Venta de Temporada)");
            AgregarTarjeta("15 de Septiembre");
            AgregarTarjeta("Semana Santa");
            AgregarTarjeta("Fiestas Decembrinas y Navidad");
            AgregarTarjeta("Recolección de Basura Anual");
            AgregarTarjeta("Mantenimiento de Red de Drenaje Anual");
        }

        private void AgregarTarjeta(string concepto)
        {
            Panel tarjeta = new Panel();
            tarjeta.Size = new Size(600, 350);
            tarjeta.BackColor = Color.White;
            tarjeta.Margin = new Padding(15);
            tarjeta.BorderStyle = BorderStyle.FixedSingle;

            Label lblTitulo = new Label();
            lblTitulo.Text = concepto;
            lblTitulo.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblTitulo.Size = new Size(560, 40);
            lblTitulo.Location = new Point(20, 20);
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;

            tarjeta.Controls.Add(lblTitulo);

            Panel panelMonto = new Panel();
            panelMonto.Size = new Size(250, 90);
            panelMonto.Location = new Point(175, 70);
            panelMonto.BackColor = Color.DeepSkyBlue;

            Label lblMonto = new Label();
            lblMonto.Text = "$0.00";
            lblMonto.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            lblMonto.ForeColor = Color.White;
            lblMonto.Dock = DockStyle.Fill;
            lblMonto.TextAlign = ContentAlignment.MiddleCenter;

            panelMonto.Controls.Add(lblMonto);
            tarjeta.Controls.Add(panelMonto);

            Label lblPagaron = new Label();
            lblPagaron.Text = "Pagaron\n0";
            lblPagaron.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblPagaron.ForeColor = Color.Green;
            lblPagaron.AutoSize = false;
            lblPagaron.Size = new Size(150, 70);
            lblPagaron.Location = new Point(120, 190);
            lblPagaron.TextAlign = ContentAlignment.MiddleCenter;

            tarjeta.Controls.Add(lblPagaron);

            Label lblPendientes = new Label();
            lblPendientes.Text = "Pendientes\n101";
            lblPendientes.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblPendientes.ForeColor = Color.Red;
            lblPendientes.AutoSize = false;
            lblPendientes.Size = new Size(180, 70);
            lblPendientes.Location = new Point(320, 190);
            lblPendientes.TextAlign = ContentAlignment.MiddleCenter;

            tarjeta.Controls.Add(lblPendientes);

            // Barra visual

            ProgressBar barra = new ProgressBar();
            barra.Location = new Point(70, 290);
            barra.Size = new Size(450, 25);
            barra.Minimum = 0;
            barra.Maximum = 100;
            barra.Value = 0;

            tarjeta.Controls.Add(barra);

            panelTarjetas.Controls.Add(tarjeta);
        }
    }
}