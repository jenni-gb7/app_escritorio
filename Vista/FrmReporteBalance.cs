using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using WinFormsScc.Controlador;

namespace WinFormsScc.Vista
{
    public class FrmReporteBalance : Form
    {
        private readonly BalanceGeneralControlador controlador =
            new BalanceGeneralControlador();

        private Label lblTotal;
        private DataGridView dgvReporte;

        private Button btnImprimir;
        private Button btnCerrar;

        private PrintDocument documento;
        private PrintPreviewDialog vistaPrevia;

        public FrmReporteBalance()
        {
            InitializeComponent();
            Load += FrmReporteBalance_Load;
        }

        private void InitializeComponent()
        {
            Text = "Reporte Balance General";
            WindowState = FormWindowState.Maximized;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.White;

            documento = new PrintDocument();
            documento.PrintPage += Documento_PrintPage;

            vistaPrevia = new PrintPreviewDialog();
            vistaPrevia.Document = documento;
        }

        private void FrmReporteBalance_Load(object sender, EventArgs e)
        {
            CrearFormulario();
            CargarDatos();
        }

        private void CrearFormulario()
        {
            Label titulo = new Label();
            titulo.Text = "REPORTE DEL BALANCE GENERAL";
            titulo.Font = new Font("Segoe UI", 24, FontStyle.Bold);
            titulo.Location = new Point(35, 30);
            titulo.AutoSize = true;

            Controls.Add(titulo);

            lblTotal = new Label();
            lblTotal.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblTotal.Location = new Point(40, 90);
            lblTotal.AutoSize = true;

            Controls.Add(lblTotal);

            dgvReporte = new DataGridView();

            dgvReporte.Location = new Point(40, 150);
            dgvReporte.Size = new Size(1450, 600);

            dgvReporte.ReadOnly = true;
            dgvReporte.AllowUserToAddRows = false;
            dgvReporte.AllowUserToDeleteRows = false;
            dgvReporte.RowHeadersVisible = false;

            dgvReporte.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvReporte.ColumnHeadersHeight = 45;

            dgvReporte.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 12, FontStyle.Bold);

            dgvReporte.DefaultCellStyle.Font =
                new Font("Segoe UI", 11);

            Controls.Add(dgvReporte);

            btnImprimir = new Button();

            btnImprimir.Text = "Imprimir";
            btnImprimir.Size = new Size(180, 50);
            btnImprimir.Location = new Point(1110, 780);
            btnImprimir.BackColor = Color.ForestGreen;
            btnImprimir.ForeColor = Color.White;
            btnImprimir.FlatStyle = FlatStyle.Flat;

            btnImprimir.Click += BtnImprimir_Click;

            Controls.Add(btnImprimir);

            btnCerrar = new Button();

            btnCerrar.Text = "Cerrar";
            btnCerrar.Size = new Size(180, 50);
            btnCerrar.Location = new Point(1310, 780);
            btnCerrar.BackColor = Color.Firebrick;
            btnCerrar.ForeColor = Color.White;
            btnCerrar.FlatStyle = FlatStyle.Flat;

            btnCerrar.Click += (s, e) => Close();

            Controls.Add(btnCerrar);
        }

                private void CargarDatos()
        {
            lblTotal.Text = "TOTAL DISPONIBLE: $" +
                controlador.ObtenerTotalDisponible().ToString("N2");

            dgvReporte.DataSource =
                controlador.ObtenerBalanceCompleto();

            if (dgvReporte.Columns.Contains("Id_concepto"))
                dgvReporte.Columns["Id_concepto"].Visible = false;

            if (dgvReporte.Columns.Contains("Monto_normal"))
                dgvReporte.Columns["Monto_normal"].Visible = false;

            if (dgvReporte.Columns.Contains("Monto_retardo"))
                dgvReporte.Columns["Monto_retardo"].Visible = false;

            if (dgvReporte.Columns.Contains("Fecha_limite"))
                dgvReporte.Columns["Fecha_limite"].Visible = false;

            if (dgvReporte.Columns.Contains("Tipo_concepto"))
                dgvReporte.Columns["Tipo_concepto"].Visible = false;

            if (dgvReporte.Columns.Contains("Nombre_concepto"))
                dgvReporte.Columns["Nombre_concepto"].HeaderText = "Concepto";

            if (dgvReporte.Columns.Contains("Pagaron"))
                dgvReporte.Columns["Pagaron"].HeaderText = "Número de Cobros";

            if (dgvReporte.Columns.Contains("TotalRecaudado"))
            {
                dgvReporte.Columns["TotalRecaudado"].HeaderText = "Subtotal";

                dgvReporte.Columns["TotalRecaudado"].DefaultCellStyle.Format =
                    "$#,##0.00";
            }
        }

        private void BtnImprimir_Click(object sender, EventArgs e)
        {
            vistaPrevia.WindowState = FormWindowState.Maximized;
            vistaPrevia.ShowDialog();
        }

        private void Documento_PrintPage(object sender,
            PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;

            Font titulo = new Font("Segoe UI", 20, FontStyle.Bold);
            Font subtitulo = new Font("Segoe UI", 12, FontStyle.Bold);
            Font texto = new Font("Segoe UI", 11);

            int y = 40;

            // LOGO
            string logo = System.IO.Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Recursos",
                "logo.png");

            if (System.IO.File.Exists(logo))
            {
                Image img = Image.FromFile(logo);
                g.DrawImage(img, 50, y, 90, 90);
            }

            g.DrawString(
                "SISTEMA DE COBROS COMUNITARIOS",
                titulo,
                Brushes.Black,
                180,
                y);

            y += 40;

            g.DrawString(
                "Santa Catarina Ixtepeji",
                subtitulo,
                Brushes.Black,
                180,
                y);

            y += 60;

            g.DrawString(
                "BALANCE GENERAL",
                new Font("Segoe UI",16,FontStyle.Bold),
                Brushes.Black,
                50,
                y);

            y += 45;

            g.DrawString(
                lblTotal.Text,
                new Font("Segoe UI",15,FontStyle.Bold),
                Brushes.DarkBlue,
                50,
                y);

            y += 60;

            // Encabezado de tabla
            g.FillRectangle(Brushes.LightGray, 50, y, 700, 30);

            g.DrawRectangle(Pens.Black, 50, y, 700, 30);

            g.DrawString("Concepto", subtitulo, Brushes.Black, 60, y + 5);
            g.DrawString("Cobros", subtitulo, Brushes.Black, 400, y + 5);
            g.DrawString("Subtotal", subtitulo, Brushes.Black, 560, y + 5);

            y += 30;

            foreach (DataGridViewRow fila in dgvReporte.Rows)
            {
                if (fila.IsNewRow)
                    continue;

                g.DrawRectangle(Pens.Black, 50, y, 700, 28);

                g.DrawString(
                    fila.Cells["Nombre_concepto"].Value.ToString(),
                    texto,
                    Brushes.Black,
                    60,
                    y + 5);

                g.DrawString(
                    fila.Cells["Pagaron"].Value.ToString(),
                    texto,
                    Brushes.Black,
                    420,
                    y + 5);

                g.DrawString(
                    "$ " + Convert.ToDouble(fila.Cells["TotalRecaudado"].Value).ToString("#,##0.00"),
                    texto,
                    Brushes.Black,
                    560,
                    y + 5);

                y += 28;
            }

            y += 40;

            g.DrawString(
                "Fecha de impresión: " +
                DateTime.Now.ToString("dd/MM/yyyy HH:mm"),
                texto,
                Brushes.Gray,
                50,
                y);
        }
    }
}