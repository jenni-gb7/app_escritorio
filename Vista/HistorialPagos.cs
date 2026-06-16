using System;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsScc.Vista
{
    public partial class HistorialPagos : Form
    {
        public HistorialPagos()
        {
            this.Load += HistorialPagos_Load;
        }

        private void HistorialPagos_Load(object sender, EventArgs e)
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
                Text = "Historial de Pagos",
                Location = new Point(100, 40),
                Font = new Font("Segoe UI", 26, FontStyle.Bold),
                ForeColor = Color.Black,
                AutoSize = true
            };
            panelContenido.Controls.Add(tituloSistema);

            // Filtros arriba
            Label lblConceptos = new Label
            {
                Text = "Conceptos:",
                Location = new Point(100, 100),
                Font = new Font("Segoe UI", 12, FontStyle.Regular),
                AutoSize = true
            };
            ComboBox cmbConceptos = new ComboBox
            {
                Location = new Point(200, 95),
                Width = 200,
                Font = new Font("Segoe UI", 12, FontStyle.Regular),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbConceptos.Items.Add("Todos los Conceptos");
            cmbConceptos.Items.Add("Semana Santa");
            cmbConceptos.Items.Add("Agua Potable Anual");
            cmbConceptos.Items.Add("Fiesta Patronal 2026");
            cmbConceptos.SelectedIndex = 0;

            Label lblBuscar = new Label
            {
                Text = "Buscar Ciudadano:",
                Location = new Point(450, 100),
                Font = new Font("Segoe UI", 12, FontStyle.Regular),
                AutoSize = true
            };
            TextBox txtBuscar = new TextBox
            {
                Location = new Point(620, 95),
                Width = 250,
                Font = new Font("Segoe UI", 12, FontStyle.Regular)
            };

            panelContenido.Controls.Add(lblConceptos);
            panelContenido.Controls.Add(cmbConceptos);
            panelContenido.Controls.Add(lblBuscar);
            panelContenido.Controls.Add(txtBuscar);

            // DataGridView para historial
            DataGridView dgvHistorial = new DataGridView
            {
                Location = new Point(100, 160),
                Width = 1000,
                Height = 400,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White
            };

            dgvHistorial.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            dgvHistorial.DefaultCellStyle.Font = new Font("Segoe UI", 11, FontStyle.Regular);

            dgvHistorial.Columns.Add("Concepto", "CONCEPTO");
            dgvHistorial.Columns.Add("Nombre", "NOMBRE");
            dgvHistorial.Columns.Add("Cantidad", "CANTIDAD");
            dgvHistorial.Columns.Add("Fecha", "FECHA");

            // Columna de acción con botón
            DataGridViewButtonColumn colAccion = new DataGridViewButtonColumn
            {
                HeaderText = "ACCIÓN",
                Text = "Reimprimir",
                UseColumnTextForButtonValue = true
            };
            dgvHistorial.Columns.Add(colAccion);

            // Ejemplo de fila
            dgvHistorial.Rows.Add("Semana Santa", "Keila Reyes Martínez", "$1000.00", "2026-06-11 02:31:48");

            dgvHistorial.CellClick += (s, ev) =>
            {
                if (ev.ColumnIndex == dgvHistorial.Columns["ACCIÓN"].Index && ev.RowIndex >= 0)
                {
                    string concepto = dgvHistorial.Rows[ev.RowIndex].Cells["Concepto"].Value.ToString();
                    string nombre = dgvHistorial.Rows[ev.RowIndex].Cells["Nombre"].Value.ToString();
                    MessageBox.Show($"Reimprimiendo recibo:\nConcepto: {concepto}\nNombre: {nombre}",
                                    "Reimprimir",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);
                }
            };

            panelContenido.Controls.Add(dgvHistorial);

            // Agregar todo al formulario
            this.Controls.Add(panelContenido);
        }
    }
}
