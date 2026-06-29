using System;
using System.Drawing;
using System.Windows.Forms;
using WinFormsScc.Controlador;

namespace WinFormsScc.Vista
{
    public partial class HistorialPagos : Form
    {
        ConceptoControlador conceptoControlador = new ConceptoControlador();
        PagoControlador pagoControlador = new PagoControlador();

        public HistorialPagos()
        {
            this.Load += HistorialPagos_Load;
        }

        DataGridView dgvHistorial;
        ComboBox cmbConceptos;
        TextBox txtBuscar;

        private void HistorialPagos_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.White;

            Panel panelContenido = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White
            };

            Panel panelTop = new Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
                BackColor = Color.White
            };

            Label lblRegresar = new Label
            {
                Text = "←",
                Font = new Font("Segoe UI", 28),
                Location = new Point(10, 15),
                AutoSize = true,
                ForeColor = Color.SlateGray,
                Cursor = Cursors.Hand
            };

            Label tituloSistema = new Label
            {
                Text = "Historial de Pagos",
                Location = new Point(70, 20),
                Font = new Font("Segoe UI", 26, FontStyle.Bold),
                ForeColor = Color.FromArgb(33, 37, 41),
                AutoSize = true
            };

            panelTop.Controls.Add(lblRegresar);
            panelTop.Controls.Add(tituloSistema);

            Panel panelFiltros = new Panel
            {
                Dock = DockStyle.Top,
                Height = 100,
                BackColor = Color.White
            };

            Label lblConceptos = new Label
            {
                Text = "Conceptos",
                Location = new Point(460, 10),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                AutoSize = true
            };

            cmbConceptos = new ComboBox
            {
                Location = new Point(460, 40),
                Width = 570,
                Font = new Font("Segoe UI", 14),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            Label lblBuscar = new Label
            {
                Text = "Buscar Ciudadano",
                Location = new Point(1055, 10),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                AutoSize = true
            };

            txtBuscar = new TextBox
            {
                Location = new Point(1055, 40),
                Width = 320,
                Font = new Font("Segoe UI", 14),
                PlaceholderText = "Nombre..."
            };

            panelFiltros.Controls.Add(lblConceptos);
            panelFiltros.Controls.Add(cmbConceptos);
            panelFiltros.Controls.Add(lblBuscar);
            panelFiltros.Controls.Add(txtBuscar);

            cmbConceptos.Items.Add("Todos los Conceptos");

            foreach (var concepto in conceptoControlador.ListarConceptos())
                cmbConceptos.Items.Add(concepto.Nombre_concepto);

            cmbConceptos.SelectedIndex = 0;

            dgvHistorial = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                RowHeadersVisible = false,
                BorderStyle = BorderStyle.None,
                BackgroundColor = Color.White,
                GridColor = Color.FromArgb(230, 230, 230),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                EnableHeadersVisualStyles = false,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
            };

            dgvHistorial.ColumnHeadersHeight = 60;

            dgvHistorial.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(248, 248, 248),
                ForeColor = Color.Gray,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Alignment = DataGridViewContentAlignment.MiddleCenter
            };

            dgvHistorial.DefaultCellStyle = new DataGridViewCellStyle
            {
                Font = new Font("Segoe UI", 12),
                ForeColor = Color.FromArgb(40, 40, 40),
                SelectionBackColor = Color.White,
                SelectionForeColor = Color.Black,
                Padding = new Padding(10),
                Alignment = DataGridViewContentAlignment.MiddleCenter
            };

            dgvHistorial.RowTemplate.Height = 70;

            dgvHistorial.Columns.Add("Concepto", "CONCEPTO");
            dgvHistorial.Columns.Add("Nombre", "NOMBRE");
            dgvHistorial.Columns.Add("Cantidad", "CANTIDAD");
            dgvHistorial.Columns.Add("Fecha", "FECHA");

            DataGridViewButtonColumn colAccion = new DataGridViewButtonColumn
            {
                Name = "Accion",
                HeaderText = "ACCIÓN",
                Text = "🖨 Reimprimir",
                UseColumnTextForButtonValue = true,
                FlatStyle = FlatStyle.Flat
            };

            dgvHistorial.Columns.Add(colAccion);

            dgvHistorial.Columns["Concepto"].FillWeight = 35;
            dgvHistorial.Columns["Nombre"].FillWeight = 25;
            dgvHistorial.Columns["Cantidad"].FillWeight = 15;
            dgvHistorial.Columns["Fecha"].FillWeight = 15;
            dgvHistorial.Columns["Accion"].FillWeight = 15;

            CargarTabla("Todos los Conceptos", "");

            cmbConceptos.SelectedIndexChanged += (s, ev) =>
            {
                CargarTabla(cmbConceptos.SelectedItem.ToString(), txtBuscar.Text);
            };

            txtBuscar.TextChanged += (s, ev) =>
            {
                CargarTabla(cmbConceptos.SelectedItem.ToString(), txtBuscar.Text);
            };

            dgvHistorial.CellFormatting += (s, ev) =>
            {
                if (ev.ColumnIndex == 4 && ev.RowIndex >= 0)
                {
                    dgvHistorial.Rows[ev.RowIndex].Cells[4].Style.BackColor =
                        Color.FromArgb(232, 243, 255);

                    dgvHistorial.Rows[ev.RowIndex].Cells[4].Style.ForeColor =
                        Color.RoyalBlue;
                }
            };

            dgvHistorial.CellClick += (s, ev) =>
            {
                if (ev.RowIndex >= 0 && ev.ColumnIndex == 4)
                {
                    string concepto = dgvHistorial.Rows[ev.RowIndex].Cells["Concepto"].Value.ToString();
                    string nombre = dgvHistorial.Rows[ev.RowIndex].Cells["Nombre"].Value.ToString();

                    MessageBox.Show(
                        $"Reimprimiendo recibo:\n\nConcepto: {concepto}\nNombre: {nombre}",
                        "Reimprimir",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            };

            lblRegresar.Click += (s, ev) =>
            {
                Control controlPadre = this.Parent;

                while (controlPadre != null && !(controlPadre is FrmPrincipal))
                    controlPadre = controlPadre.Parent;

                if (controlPadre is FrmPrincipal principal)
                    principal.AbrirFormulario(new Dashboard());
            };

            panelContenido.Controls.Add(dgvHistorial);
            panelContenido.Controls.Add(panelFiltros);
            panelContenido.Controls.Add(panelTop);

            this.Controls.Add(panelContenido);
        }

        private void CargarTabla(string concepto, string nombre)
        {
            dgvHistorial.Rows.Clear();

            foreach (var pago in pagoControlador.FiltrarPagos(concepto, nombre))
            {
                dgvHistorial.Rows.Add(
                    pago.Concepto,
                    pago.Nombre,
                    "$" + pago.Total.ToString("N2"),
                    pago.FechaHora.ToString("yyyy-MM-dd\nHH:mm:ss")
                );
            }
        }
    }
}