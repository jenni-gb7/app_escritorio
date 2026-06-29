using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using WinFormsScc.Controlador;
using WinFormsScc.Modelo;

namespace WinFormsScc.Vista
{
    public partial class ConfiguracionForm : Form
    {
        private readonly ConceptoControlador controlador = new ConceptoControlador();

        private DataGridView dgvCuotas;
        private Button btnAgregar;
        private Label lblTitulo;

        public ConfiguracionForm()
        {
            this.Load += Configuracion_Load;
        }

        private void Configuracion_Load(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Maximized;
            BackColor = Color.FromArgb(245, 247, 250);

            CrearInterfaz();
            CargarDatos();

            btnAgregar.Click += BtnAgregar_Click;
        }

        private void CrearInterfaz()
        {
            Panel panelPrincipal = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(245, 247, 250)
            };

            Controls.Clear();
            Controls.Add(panelPrincipal);

            lblTitulo = new Label
            {
                Text = "Configuración del Sistema",
                Font = new Font("Segoe UI", 28, FontStyle.Bold),
                ForeColor = Color.FromArgb(45, 45, 45),
                AutoSize = true,
                Location = new Point(40, 30)
            };
            panelPrincipal.Controls.Add(lblTitulo);

            Label lblSubtitulo = new Label
            {
                Text = "Administración de conceptos y cuotas",
                Font = new Font("Segoe UI", 12),
                ForeColor = Color.Gray,
                AutoSize = true,
                Location = new Point(42, 75)
            };
            panelPrincipal.Controls.Add(lblSubtitulo);

            btnAgregar = new Button
            {
                Text = "➕ Agregar Concepto",
                Width = 190,
                Height = 42,
                Location = new Point(1120, 40),
                BackColor = Color.FromArgb(33, 150, 243),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnAgregar.FlatAppearance.BorderSize = 0;
            panelPrincipal.Controls.Add(btnAgregar);

            Panel tarjeta = new Panel
            {
                Width = 1280,
                Height = 620,
                Location = new Point(40, 120),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            panelPrincipal.Controls.Add(tarjeta);

            Label lblTabla = new Label
            {
                Text = "Conceptos registrados",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(20, 20)
            };
            tarjeta.Controls.Add(lblTabla);

            dgvCuotas = new DataGridView
            {
                Location = new Point(20, 60),
                Width = 1235,
                Height = 520,

                ReadOnly = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,

                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,

                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,

                EditMode = DataGridViewEditMode.EditProgrammatically
            };

            dgvCuotas.EnableHeadersVisualStyles = false;

            dgvCuotas.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(33, 150, 243);
            dgvCuotas.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvCuotas.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11, FontStyle.Bold);

            dgvCuotas.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dgvCuotas.RowTemplate.Height = 40;

            dgvCuotas.Columns.Add("Id", "ID");
            dgvCuotas.Columns["Id"].Visible = false;

            dgvCuotas.Columns.Add("Nombre", "FESTIVIDAD");
            dgvCuotas.Columns.Add("Normal", "CUOTA NORMAL");
            dgvCuotas.Columns.Add("Retardo", "CUOTA RETARDO");
            dgvCuotas.Columns.Add("Fecha", "FECHA LÍMITE");

            dgvCuotas.Columns.Add("Editar", "EDITAR");
            dgvCuotas.Columns.Add("Eliminar", "ELIMINAR");

            dgvCuotas.CellClick += dgvCuotas_CellClick;

            tarjeta.Controls.Add(dgvCuotas);
        }

        private void CargarDatos()
        {
            dgvCuotas.Rows.Clear();

            List<Concepto> lista = controlador.ListarConceptos();

            foreach (Concepto c in lista)
            {
                dgvCuotas.Rows.Add(
                    c.Id_concepto,
                    c.Nombre_concepto,
                    c.Monto_normal,
                    c.Monto_retardo,
                    c.Fecha_limite?.ToString("yyyy-MM-dd") ?? "",
                    "Editar",
                    "Eliminar"
                );
            }
        }

        // ✅ AGREGAR CONCEPTO
        private void BtnAgregar_Click(object sender, EventArgs e)
        {
            using (var frm = new AgregarConceptoForm())
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    if (controlador.InsertarConcepto(frm.NuevoConcepto))
                    {
                       
                        CargarDatos();

                        RefrescarDashboard();
                    }
                    else
                    {
                        MessageBox.Show("No se pudo agregar.");
                    }
                }
            }
        }

        private void dgvCuotas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow fila = dgvCuotas.Rows[e.RowIndex];
            string columna = dgvCuotas.Columns[e.ColumnIndex].Name;

            // ELIMINAR
            if (columna == "Eliminar")
            {
                int id = Convert.ToInt32(fila.Cells["Id"].Value);

                if (MessageBox.Show("¿Eliminar?", "Confirmar",
                    MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    controlador.EliminarConcepto(id);
                    CargarDatos();

                    RefrescarDashboard();
                }
            }

            // EDITAR
            if (columna == "Editar")
            {
                int id = Convert.ToInt32(fila.Cells["Id"].Value);

                Concepto c = new Concepto
                {
                    Id_concepto = id,
                    Nombre_concepto = fila.Cells["Nombre"].Value?.ToString(),

                    Monto_normal = double.TryParse(fila.Cells["Normal"].Value?.ToString(), out double n) ? n : 0,
                    Monto_retardo = double.TryParse(fila.Cells["Retardo"].Value?.ToString(), out double r) ? r : 0,

                    Fecha_limite = DateTime.TryParse(fila.Cells["Fecha"].Value?.ToString(), out DateTime f)
                        ? f
                        : (DateTime?)null
                };

                using (EditarConceptoForm frm = new EditarConceptoForm(c))
                {
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        bool result = controlador.ActualizarConcepto(frm.ConceptoEditado);

                        if (result)
                        {
                            CargarDatos();
                            RefrescarDashboard();
                        }
                        else
                        {
                            MessageBox.Show("No se pudo actualizar");
                        }
                    }
                }
            }
        }

       
        private void RefrescarDashboard()
        {
            Dashboard dash = Application.OpenForms
                .OfType<Dashboard>()
                .FirstOrDefault();

            dash?.ActualizarDashboard();
        }
    }
}