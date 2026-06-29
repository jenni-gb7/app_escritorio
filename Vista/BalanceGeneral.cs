using System;
using System.Drawing;
using System.Windows.Forms;
using WinFormsScc.Controlador;

namespace WinFormsScc.Vista
{
    public partial class BalanceGeneral : Form
    {
        private readonly BalanceGeneralControlador balanceControlador =
            new BalanceGeneralControlador();

        private Label lblTotal;
        private DataGridView dgvConceptos;

        public BalanceGeneral()
        {
            this.Load += BalanceGeneral_Load;
        }

        private void BalanceGeneral_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.White;
            this.Controls.Clear();

            

            Panel panelContenido = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                AutoScroll = true
            };

            // TÍTULO
            Label tituloSistema = new Label
            {
                Text = "Balance General",
                Location = new Point(25, 20),
                Font = new Font("Segoe UI", 26, FontStyle.Bold),
                ForeColor = Color.FromArgb(33, 37, 41),
                AutoSize = true
            };

            panelContenido.Controls.Add(tituloSistema);

            // BOTÓN IMPRIMIR
            Button btnImprimir = new Button
            {
                Text = "🖨  Imprimir Reporte",
                Size = new Size(210, 45),
                Location = new Point(1280, 25),
                BackColor = Color.FromArgb(245, 133, 24),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Cursor = Cursors.Hand
            };

            btnImprimir.FlatAppearance.BorderSize = 0;

            panelContenido.Controls.Add(btnImprimir);
            btnImprimir.FlatAppearance.BorderSize = 0;

            btnImprimir.Click += BtnImprimir_Click;

            panelContenido.Controls.Add(btnImprimir);



            // PANEL TOTAL
            Panel panelTotal = new Panel
            {
                Size = new Size(1485, 160),
                Location = new Point(25, 90),
                BackColor = Color.FromArgb(52, 73, 94)
            };

            // TEXTO SUPERIOR
            Label lblTituloCaja = new Label
            {
                Text = "TOTAL DISPONIBLE EN CAJA",
                Location = new Point(40, 35),
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.Gainsboro,
                AutoSize = true
            };

            panelTotal.Controls.Add(lblTituloCaja);

            // TOTAL
            lblTotal = new Label
            {
                Text = "$0.00",
                Location = new Point(40, 75),
                Font = new Font("Segoe UI", 34, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true
            };

            panelTotal.Controls.Add(lblTotal);

            // ÍCONO
            Label lblIcono = new Label
            {
                Text = "🏦",
                Font = new Font("Segoe UI Emoji", 54),
                ForeColor = Color.FromArgb(120, 140, 160),
                AutoSize = true,
                Location = new Point(1350, 40)
            };

            panelTotal.Controls.Add(lblIcono);

            panelContenido.Controls.Add(panelTotal);

            // DESGLOSE
            Label lblDesglose = new Label
            {
                Text = "📋  Desglose por Conceptos",
                Location = new Point(40, 300),
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.FromArgb(90, 110, 130),
                AutoSize = true
            };

            panelContenido.Controls.Add(lblDesglose);

            // TABLA
            dgvConceptos = new DataGridView
            {
                Location = new Point(40, 350),
                Size = new Size(1470, 420),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BorderStyle = BorderStyle.None,
                BackgroundColor = Color.White,
                RowHeadersVisible = false,
            
            };


            dgvConceptos.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 12, FontStyle.Bold);

            dgvConceptos.ColumnHeadersDefaultCellStyle.BackColor =
                Color.White;

            dgvConceptos.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.FromArgb(120, 140, 160);

            dgvConceptos.EnableHeadersVisualStyles = false;

            dgvConceptos.DefaultCellStyle.Font =
                new Font("Segoe UI", 11);

            dgvConceptos.DefaultCellStyle.SelectionBackColor =
                Color.White;

            dgvConceptos.DefaultCellStyle.SelectionForeColor =
                Color.Black;

            dgvConceptos.RowTemplate.Height = 45;

            panelContenido.Controls.Add(dgvConceptos);

            this.Controls.Add(panelContenido);

            // Encabezado fijo
            dgvConceptos.ColumnHeadersHeight = 45;
            dgvConceptos.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            CargarBalance();
        }

        private void CargarBalance()
        {
            double total = balanceControlador.ObtenerTotalDisponible();

            lblTotal.Text = $"Total Disponible: ${total:##,##0.00}";

            dgvConceptos.DataSource =
                balanceControlador.ObtenerBalanceCompleto();

            if (dgvConceptos.Columns.Contains("Id_concepto"))
                dgvConceptos.Columns["Id_concepto"].Visible = false;

            if (dgvConceptos.Columns.Contains("Monto_normal"))
                dgvConceptos.Columns["Monto_normal"].Visible = false;

            if (dgvConceptos.Columns.Contains("Monto_retardo"))
                dgvConceptos.Columns["Monto_retardo"].Visible = false;

            if (dgvConceptos.Columns.Contains("Fecha_limite"))
                dgvConceptos.Columns["Fecha_limite"].Visible = false;

            if (dgvConceptos.Columns.Contains("Tipo_concepto"))
                dgvConceptos.Columns["Tipo_concepto"].Visible = false;

            if (dgvConceptos.Columns.Contains("Nombre_concepto"))
                dgvConceptos.Columns["Nombre_concepto"].HeaderText = "Concepto";

            if (dgvConceptos.Columns.Contains("Pagaron"))
                dgvConceptos.Columns["Pagaron"].HeaderText = "Número de Cobros";

            if (dgvConceptos.Columns.Contains("TotalRecaudado"))
            {
                dgvConceptos.Columns["TotalRecaudado"].HeaderText = "Subtotal Recaudado";
                dgvConceptos.Columns["TotalRecaudado"].DefaultCellStyle.Format = "$#,##0.00";
            }
        }

        private void BtnImprimir_Click(object sender, EventArgs e)
        {
            FrmReporteBalance frm = new FrmReporteBalance();
            frm.ShowDialog();
        }
    }
}