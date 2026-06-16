using System;
using System.Drawing;
using System.Windows.Forms;
using WinFormsScc.Controlador;
using WinFormsScc.DAO;
using WinFormsScc.Modelo;

namespace WinFormsScc.Vista
{
    public class Cooperacion : Form
    {
        private TextBox txtCiudadano;
        private ComboBox cmbConcepto;

        private Label lblMonto;
        private Label lblTotal;

        private ControladorRegistro controlador;

        public Cooperacion()
        {
            controlador = new ControladorRegistro();
            this.Load += LoadForm;
        }

        private void LoadForm(object sender, EventArgs e)
        {
            this.Size = new Size(700, 400);

            txtCiudadano = new TextBox { Location = new Point(200, 50), Width = 250 };

            cmbConcepto = new ComboBox
            {
                Location = new Point(200, 100),
                Width = 250,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            lblMonto = new Label { Location = new Point(200, 150), Width = 300 };
            lblTotal = new Label { Location = new Point(200, 200), Width = 300, ForeColor = Color.Green };

            Button btn = new Button { Text = "Registrar", Location = new Point(200, 250) };
            btn.Click += Registrar;

            this.Controls.AddRange(new Control[]
            {
                new Label { Text="Ciudadano:", Location=new Point(50,50)},
                txtCiudadano,
                new Label { Text="Concepto:", Location=new Point(50,100)},
                cmbConcepto,
                lblMonto,
                lblTotal,
                btn
            });

            CargarConceptos();
        }

        private void CargarConceptos()
        {
            cmbConcepto.DataSource = controlador.ObtenerConceptosCooperacion();
            cmbConcepto.DisplayMember = "Nombre_concepto";

            cmbConcepto.SelectionChangeCommitted += (s, e) =>
            {
                if (cmbConcepto.SelectedItem is Concepto c)
                {
                    lblMonto.Text = $"Cuota Normal: ${c.Monto_normal:F2}";
                    lblTotal.Text = $"{c.Monto_normal:F2}";
                }
            };
        }

        private void Registrar(object sender, EventArgs e)
        {
            var cdao = new CiudadanoDAO();
            var ciudadano = cdao.BuscarPorNombre(txtCiudadano.Text.Trim());

            if (ciudadano == null)
            {
                MessageBox.Show("Ciudadano no encontrado");
                return;
            }

            var concepto = (Concepto)cmbConcepto.SelectedItem;

            var r = controlador.RegistrarPago(
                concepto.Id_concepto,
                ciudadano.Id,
                concepto.Monto_normal
            );

            MessageBox.Show(r.Item2);
        }
    }
}