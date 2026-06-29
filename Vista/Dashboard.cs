using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using WinFormsScc.Controlador;
using WinFormsScc.Modelo;
using System.Linq;

namespace WinFormsScc.Vista
{
    public class Dashboard : Form
    {
        private FlowLayoutPanel panelTarjetas;
        private DashboardControlador controlador;

        public Dashboard()
        {
            controlador = new DashboardControlador();

            Inicializar();
        }

        private void Inicializar()
        {
            BackColor = Color.White;
            WindowState = FormWindowState.Maximized;

            Label titulo = new Label();
            titulo.Text = "ESTADO DE PAGOS COMUNITARIOS";
            titulo.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            titulo.AutoSize = true;
            titulo.Location = new Point(20, 20);

            Controls.Add(titulo);

            panelTarjetas = new FlowLayoutPanel();
            panelTarjetas.Dock = DockStyle.Fill;
            panelTarjetas.Padding = new Padding(20, 80, 20, 20);
            panelTarjetas.AutoScroll = true;
            panelTarjetas.WrapContents = true;

            Controls.Add(panelTarjetas);

            CrearTarjetas();
        }

        private void CrearSeccion(
      string titulo,
      List<WinFormsScc.Modelo.Dashboard> elementos)
        {
            Label lblTitulo = new Label();

            lblTitulo.Text = titulo;
            lblTitulo.Font = new Font(
                "Segoe UI",
                22,
                FontStyle.Bold);

            lblTitulo.ForeColor = Color.DarkBlue;
            lblTitulo.AutoSize = false;
            lblTitulo.Size = new Size(2000, 60);
            lblTitulo.Margin = new Padding(10, 30, 10, 20);

            panelTarjetas.Controls.Add(lblTitulo);

            foreach (WinFormsScc.Modelo.Dashboard item in elementos)
            {
                if (item.EsImpuesto)
                {
                    AgregarTarjetaImpuesto(
                     item.Concepto,
                     item.TotalRecaudado,
                     item.Transacciones,
                     item.MontoNormal);
                }
                else
                {
                    AgregarTarjetaCooperacion(
                     item.Concepto,
                     item.TotalRecaudado,
                     item.Pagaron,
                     item.Pendientes,
                     item.MontoNormal,
                     item.MontoRetardo);
                }
            }

            Panel separador = new Panel();
            separador.Size = new Size(2000, 25);

            panelTarjetas.Controls.Add(separador);
        }

        private void CrearTarjetas()
        {
            panelTarjetas.Controls.Clear();

            List<WinFormsScc.Modelo.Dashboard> lista =
                controlador.ObtenerDashboard();

            CrearSeccion(
                "IMPUESTOS",
                lista.Where(x => x.Categoria == "IMPUESTO").ToList());

            CrearSeccion(
                "COOPERACIONES",
                lista.Where(x => x.Categoria == "COOPERACION").ToList());

            CrearSeccion(
                "SERVICIOS",
                lista.Where(x => x.Categoria == "SERVICIO").ToList());
        }

        private void AgregarTarjetaImpuesto(
        string concepto,
        decimal total,
        int transacciones,
        decimal montoNormal)
        {
            Panel tarjeta = new Panel();
            tarjeta.Size = new Size(720, 700);
            tarjeta.BackColor = Color.White;
            tarjeta.BorderStyle = BorderStyle.FixedSingle;
            tarjeta.Margin = new Padding(15);

            Label lblTitulo = new Label();
            lblTitulo.Text = concepto.ToUpper();
            lblTitulo.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblTitulo.Size = new Size(680, 40);
            lblTitulo.Location = new Point(20, 20);
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;

            tarjeta.Controls.Add(lblTitulo);

            Panel panelMonto = new Panel();
            panelMonto.Size = new Size(350, 100);
            panelMonto.Location = new Point(185, 70);
            panelMonto.BackColor = Color.FromArgb(58, 149, 214);

            Label lblMonto = new Label();
            lblMonto.Dock = DockStyle.Fill;
            lblMonto.ForeColor = Color.White;
            lblMonto.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblMonto.TextAlign = ContentAlignment.MiddleCenter;
            lblMonto.Text =
                "Total Recaudado General\n$" +
                total.ToString("N2");

            panelMonto.Controls.Add(lblMonto);
            tarjeta.Controls.Add(panelMonto);

            // MONTO NORMAL
            Label lblMontoNormal = new Label();
            lblMontoNormal.Text =
                "Monto Normal: $" +
                montoNormal.ToString("N2");

            lblMontoNormal.Font =
                new Font("Segoe UI", 11, FontStyle.Bold);

            lblMontoNormal.ForeColor =
                Color.SeaGreen;

            lblMontoNormal.Size =
                new Size(300, 30);

            lblMontoNormal.Location =
                new Point(210, 180);

            lblMontoNormal.TextAlign =
                ContentAlignment.MiddleCenter;

            tarjeta.Controls.Add(lblMontoNormal);

            Label lblTransTitulo = new Label();
            lblTransTitulo.Text =
                "Transacciones Registradas (Mes Actual)";

            lblTransTitulo.Font =
                new Font("Segoe UI", 12);

            lblTransTitulo.ForeColor =
                Color.DimGray;

            lblTransTitulo.Size =
                new Size(500, 30);

            lblTransTitulo.Location =
                new Point(110, 220);

            lblTransTitulo.TextAlign =
                ContentAlignment.MiddleCenter;

            tarjeta.Controls.Add(lblTransTitulo);

            Label lblTrans = new Label();
            lblTrans.Text =
                transacciones.ToString();

            lblTrans.ForeColor =
                Color.FromArgb(58, 149, 214);

            lblTrans.Font =
                new Font("Segoe UI", 24, FontStyle.Bold);

            lblTrans.Size =
                new Size(500, 50);

            lblTrans.Location =
                new Point(110, 250);

            lblTrans.TextAlign =
                ContentAlignment.MiddleCenter;

            tarjeta.Controls.Add(lblTrans);

            Panel grafica = new Panel();
            grafica.Size = new Size(640, 320);
            grafica.Location = new Point(35, 330);
            grafica.BackColor = Color.White;

            DibujarGraficaBarras(
                grafica,
                transacciones);

            tarjeta.Controls.Add(grafica);

            panelTarjetas.Controls.Add(tarjeta);
        }

        private void AgregarTarjetaCooperacion(
        string concepto,
        decimal total,
        int pagaron,
        int pendientes,
        decimal montoNormal,
        decimal montoRetardo)
        {
            Panel tarjeta = new Panel();
            tarjeta.Size = new Size(720, 600);
            tarjeta.BackColor = Color.White;
            tarjeta.BorderStyle = BorderStyle.FixedSingle;
            tarjeta.Margin = new Padding(15);

            Label lblTitulo = new Label();
            lblTitulo.Text = concepto;
            lblTitulo.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblTitulo.Size = new Size(680, 40);
            lblTitulo.Location = new Point(20, 20);
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;

            tarjeta.Controls.Add(lblTitulo);

            Panel panelMonto = new Panel();
            panelMonto.Size = new Size(350, 100);
            panelMonto.Location = new Point(180, 70);
            panelMonto.BackColor = Color.DeepSkyBlue;

            Label lblMonto = new Label();
            lblMonto.Dock = DockStyle.Fill;
            lblMonto.ForeColor = Color.White;
            lblMonto.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblMonto.TextAlign = ContentAlignment.MiddleCenter;
            lblMonto.Text =
                "Total Recaudado\n$" +
                total.ToString("N2");

            panelMonto.Controls.Add(lblMonto);
            tarjeta.Controls.Add(panelMonto);

            // MONTO NORMAL
            Label lblNormal = new Label();
            lblNormal.Text =
                "Monto Normal: $" +
                montoNormal.ToString("N2");

            lblNormal.Font =
                new Font("Segoe UI", 11, FontStyle.Bold);

            lblNormal.ForeColor =
                Color.SeaGreen;

            lblNormal.Size =
                new Size(250, 30);

            lblNormal.Location =
                new Point(90, 185);

            tarjeta.Controls.Add(lblNormal);

            // MONTO RETARDO
            Label lblRetardo = new Label();
            lblRetardo.Text =
                "Monto Retardo: $" +
                montoRetardo.ToString("N2");

            lblRetardo.Font =
                new Font("Segoe UI", 11, FontStyle.Bold);

            lblRetardo.ForeColor =
                Color.IndianRed;

            lblRetardo.Size =
                new Size(250, 30);

            lblRetardo.Location =
                new Point(390, 185);

            tarjeta.Controls.Add(lblRetardo);

            Label lblPagaron = new Label();
            lblPagaron.Text =
                "Ya Pagaron\n" + pagaron;

            lblPagaron.ForeColor =
                Color.Green;

            lblPagaron.Font =
                new Font("Segoe UI", 16, FontStyle.Bold);

            lblPagaron.Size =
                new Size(200, 70);

            lblPagaron.Location =
                new Point(90, 220);

            lblPagaron.TextAlign =
                ContentAlignment.MiddleCenter;

            tarjeta.Controls.Add(lblPagaron);

            Label lblPendientes = new Label();
            lblPendientes.Text =
                "Pendientes\n" + pendientes;

            lblPendientes.ForeColor =
                Color.Red;

            lblPendientes.Font =
                new Font("Segoe UI", 16, FontStyle.Bold);

            lblPendientes.Size =
                new Size(200, 70);

            lblPendientes.Location =
                new Point(430, 220);

            lblPendientes.TextAlign =
                ContentAlignment.MiddleCenter;

            tarjeta.Controls.Add(lblPendientes);

            Label lblPoblacion = new Label();
            lblPoblacion.Text =
                "Población Comunitaria Activa: " +
                (pagaron + pendientes) +
                " ciudadanos";

            lblPoblacion.Size =
                new Size(500, 30);

            lblPoblacion.Location =
                new Point(110, 300);

            lblPoblacion.TextAlign =
                ContentAlignment.MiddleCenter;

            lblPoblacion.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

            tarjeta.Controls.Add(lblPoblacion);

            Panel grafica = new Panel();
            grafica.Size = new Size(350, 180);
            grafica.Location = new Point(180, 340);
            grafica.BackColor = Color.White;

            DibujarGraficaPastel(
                grafica,
                pagaron,
                pendientes);

            tarjeta.Controls.Add(grafica);

            panelTarjetas.Controls.Add(tarjeta);
        }
        private void DibujarGraficaPastel(
            Panel panel,
            int pagaron,
            int pendientes)
        {
            panel.Paint += (s, e) =>
            {
                int total = pagaron + pendientes;

                if (total == 0)
                    return;

                float angulo =
                    (float)pagaron * 360 / total;

                Rectangle rect =
                    new Rectangle(10, 10, 140, 140);

                e.Graphics.FillPie(
                    Brushes.LimeGreen,
                    rect,
                    0,
                    angulo);

                e.Graphics.FillPie(
                    Brushes.Red,
                    rect,
                    angulo,
                    360 - angulo);

                e.Graphics.FillRectangle(
                    Brushes.LimeGreen,
                    190,
                    40,
                    15,
                    15);

                e.Graphics.DrawString(
                    "Pagaron",
                    new Font("Segoe UI", 9),
                    Brushes.Black,
                    215,
                    38);

                e.Graphics.FillRectangle(
                    Brushes.Red,
                    190,
                    80,
                    15,
                    15);

                e.Graphics.DrawString(
                    "Pendientes",
                    new Font("Segoe UI", 9),
                    Brushes.Black,
                    215,
                    78);
            };
        }

        private void DibujarGraficaBarras(
    Panel panel,
    int valor)
        {
            panel.Paint += (s, e) =>
            {
                Graphics g = e.Graphics;

                g.SmoothingMode =
                    System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                g.Clear(Color.White);

                int ancho = panel.Width;
                int alto = panel.Height;

                Font fuente =
                    new Font("Segoe UI", 10);

                Font fuenteTitulo =
                    new Font(
                        "Segoe UI",
                        10,
                        FontStyle.Bold);

                int margenIzq = 40;
                int margenInf = 40;
                int margenSup = 40;

                int baseY = alto - margenInf;

                int maximo = valor;

                if (maximo < 5)
                    maximo = 5;

                // Líneas horizontales
                for (int i = 0; i <= maximo; i++)
                {
                    int y =
                        baseY -
                        ((baseY - margenSup) * i / maximo);

                    g.DrawLine(
                        Pens.LightGray,
                        margenIzq,
                        y,
                        ancho - 20,
                        y);

                    g.DrawString(
                        i.ToString(),
                        fuente,
                        Brushes.DimGray,
                        10,
                        y - 8);
                }

                // Ejes
                g.DrawLine(
                    Pens.Gray,
                    margenIzq,
                    margenSup,
                    margenIzq,
                    baseY);

                g.DrawLine(
                    Pens.Gray,
                    margenIzq,
                    baseY,
                    ancho - 20,
                    baseY);

                // Altura proporcional
                int alturaMaxima =
                    baseY - margenSup;

                int alturaBarra =
                    (alturaMaxima * valor) / maximo;

                Rectangle barra =
                    new Rectangle(
                        90,
                        baseY - alturaBarra,
                        ancho - 180,
                        alturaBarra);

                g.FillRectangle(
                    Brushes.DeepSkyBlue,
                    barra);

                g.DrawRectangle(
                    Pens.SteelBlue,
                    barra);

                // Valor arriba de la barra
                g.DrawString(
                    valor.ToString(),
                    new Font(
                        "Segoe UI",
                        12,
                        FontStyle.Bold),
                    Brushes.Black,
                    barra.X + (barra.Width / 2) - 10,
                    barra.Y - 30);

                // Texto inferior
                g.DrawString(
                    "Mes Actual",
                    fuente,
                    Brushes.DimGray,
                    ancho / 2 - 35,
                    baseY + 10);

                // Título
                g.DrawString(
                    "Módulo de Recaudación Externa / Ambulaje",
                    fuenteTitulo,
                    Brushes.DimGray,
                    ancho / 2 - 130,
                    5);
            };
        }
        public void ActualizarDashboard()
        {
            CrearTarjetas();
        }
    }


}