using System;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsScc.Vista
{
    public partial class BalanceGeneral : Form
    {
        public BalanceGeneral()
        {
            this.Load += BalanceGeneral_Load;
        }

        private void BalanceGeneral_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.White;

            // Panel central (contenido principal)
            Panel panelContenido = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White
            };

            // Título dentro del panel blanco
            Label tituloSistema = new Label
            {
                Text = "Balance General",
                Location = new Point(100, 40),
                Font = new Font("Segoe UI", 26, FontStyle.Bold),
                ForeColor = Color.Black,
                AutoSize = true
            };
            panelContenido.Controls.Add(tituloSistema);

            // Caja de total disponible
            Panel panelTotal = new Panel
            {
                Width = 400,
                Height = 100,
                Location = new Point(100, 100),
                BackColor = Color.FromArgb(3, 24, 70)
            };

            Label lblTotal = new Label
            {
                Text = "Total Disponible: $1000.00",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.White
            };
            panelTotal.Controls.Add(lblTotal);
            panelContenido.Controls.Add(panelTotal);

            // Label desglose
            Label lblDesglose = new Label
            {
                Text = "Desglose por Conceptos",
                Location = new Point(100, 220),
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.Black,
                AutoSize = true
            };
            panelContenido.Controls.Add(lblDesglose);

            // DataGridView para conceptos
            DataGridView dgvConceptos = new DataGridView
            {
                Location = new Point(100, 260),
                Width = 800,
                Height = 300,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White
            };

            dgvConceptos.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            dgvConceptos.DefaultCellStyle.Font = new Font("Segoe UI", 11, FontStyle.Regular);

            dgvConceptos.Columns.Add("Concepto", "Concepto");
            dgvConceptos.Columns.Add("NumeroCobros", "Número de Cobros");
            dgvConceptos.Columns.Add("Subtotal", "Subtotal Recaudado");

            // Filas de ejemplo
            dgvConceptos.Rows.Add("Derecho de Piso (Venta Ambulante)", "0", "$0.00");
            dgvConceptos.Rows.Add("Fiesta Patronal 2026", "0", "$0.00");
            dgvConceptos.Rows.Add("Agua Potable Anual", "0", "$0.00");
            dgvConceptos.Rows.Add("Derecho de Piso (Venta de Temporada o Fiestas Patronales)", "0", "$0.00");
            dgvConceptos.Rows.Add("Semana Santa", "1", "$1000.00");
            dgvConceptos.Rows.Add("Fiestas Decembrinas y Navidad", "0", "$0.00");

            panelContenido.Controls.Add(dgvConceptos);

            // Botón imprimir
            Button btnImprimir = new Button
            {
                Text = "Imprimir Reporte",
                Location = new Point(950, 260),
                Width = 200,
                Height = 45,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                BackColor = Color.Orange,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnImprimir.FlatAppearance.BorderSize = 0;
            btnImprimir.Click += (s, ev) =>
            {
                MessageBox.Show("Generando reporte de Balance General...", "Imprimir", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };
            panelContenido.Controls.Add(btnImprimir);

            // Nota al pie
            Label lblNota = new Label
            {
                Text = "Este reporte refleja el total de ingresos netos registrados en el sistema SCC.\nSanta Catarina Ixtepeji, Oaxaca.",
                Location = new Point(100, 580),
                Font = new Font("Segoe UI", 10, FontStyle.Italic),
                ForeColor = Color.Gray,
                AutoSize = true
            };
            panelContenido.Controls.Add(lblNota);

            // Agregar todo al formulario
            this.Controls.Add(panelContenido);
        }
    }
}
