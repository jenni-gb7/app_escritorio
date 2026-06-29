using System;
using System.Drawing;
using System.Windows.Forms;
using WinFormsScc.Controlador;
using WinFormsScc.Modelo;

namespace WinFormsScc.Vista
{
    public partial class Impuesto : Form
    {
        private readonly ImpuestoControlador controlador = new ImpuestoControlador();
        ErrorProvider error = new ErrorProvider();
        public Impuesto()
        {
            this.Load += Impuesto_Load;
        }

        private void Impuesto_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.FromArgb(240, 240, 240);

            // PANEL PRINCIPAL
            Panel panelPrincipal = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(240, 240, 240)
            };

            // TARJETA CENTRAL
            Panel tarjeta = new Panel
            {
                Size = new Size(1200, 700),
                BackColor = Color.White,
                Location = new Point(150, 40)
            };

            // PANEL SUPERIOR
            Panel panelSuperior = new Panel
            {
                Dock = DockStyle.Top,
                Height = 90,
                BackColor = Color.White
            };

            // BOTÓN REGRESAR
            Button btnRegresar = new Button
            {
                Text = "←",
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Size = new Size(60, 60),
                Location = new Point(20, 15),
                BackColor = Color.White,
                ForeColor = Color.Black,
                Cursor = Cursors.Hand
            };

            btnRegresar.FlatAppearance.BorderSize = 0;

            btnRegresar.Click += (s, ev) =>
            {
                Control controlPadre = this.Parent;

                while (controlPadre != null && !(controlPadre is FrmPrincipal))
                {
                    controlPadre = controlPadre.Parent;
                }

                FrmPrincipal principal = controlPadre as FrmPrincipal;

                if (principal != null)
                {
                    principal.AbrirFormulario(new RegistroPago());
                }
            };

            // TÍTULO
            Label tituloPrincipal = new Label
            {
                Text = "Registrar Pago",
                Font = new Font("Segoe UI", 24, FontStyle.Regular),
                AutoSize = true,
                Location = new Point(100, 22),
                ForeColor = Color.Black
            };

            // BOTÓN IMPUESTO
            Button btnImpuesto = new Button
            {
                Text = "IMPUESTO",
                Size = new Size(130, 40),
                Location = new Point(1000, 20),
                BackColor = Color.RoyalBlue,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };

            btnImpuesto.FlatAppearance.BorderSize = 0;

            panelSuperior.Controls.Add(btnRegresar);
            panelSuperior.Controls.Add(tituloPrincipal);
            panelSuperior.Controls.Add(btnImpuesto);

            Panel panelContenido = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White
            };

            // Nombre del Ciudadano (fijo)
            Label lblCiudadano = new Label { Text = "Nombre del Ciudadano:", Location = new Point(100, 120), Font = new Font("Segoe UI", 12), AutoSize = true };
            TextBox txtCiudadano = new TextBox { Location = new Point(350, 115), Width = 400, Text = "VENDEDOR AMBULANTE / FORÁNEO", ReadOnly = true };
            panelContenido.Controls.Add(lblCiudadano);
            panelContenido.Controls.Add(txtCiudadano);

            // Nombre del Vendedor
            Label lblVendedor = new Label { Text = "Nombre del Vendedor / Empresa Externa:", Location = new Point(100, 170), Font = new Font("Segoe UI", 12), AutoSize = true };
            TextBox txtVendedor = new TextBox
            {
                Location = new Point(500, 165),
                Width = 500,
                Height = 35,
                Font = new Font("Segoe UI", 12),
                PlaceholderText = "Ingrese el nombre completo del contribuyente"
            };
            panelContenido.Controls.Add(lblVendedor);
            panelContenido.Controls.Add(txtVendedor);

            // Concepto de Cobro
            Label lblConcepto = new Label { Text = "Concepto de Cobro:", Location = new Point(100, 220), Font = new Font("Segoe UI", 12), AutoSize = true };
            ComboBox cmbConcepto = new ComboBox
            {
                Location = new Point(300, 215),
                Width = 300,
                Font = new Font("Segoe UI", 12),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            panelContenido.Controls.Add(lblConcepto);
            panelContenido.Controls.Add(cmbConcepto);

            // Monto de Concepto (ComboBox)
            Label lblMonto = new Label { Text = "Monto de Concepto:", Location = new Point(100, 270), Font = new Font("Segoe UI", 12), AutoSize = true };
            ComboBox cmbMonto = new ComboBox
            {
                Location = new Point(300, 265),
                Width = 200,
                Font = new Font("Segoe UI", 12),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbMonto.Items.Add("Primero seleccione un concepto");
            cmbMonto.SelectedIndex = 0;
            panelContenido.Controls.Add(lblMonto);
            panelContenido.Controls.Add(cmbMonto);

            // Total a Confirmar (ComboBox con contorno y verde)
            Label lblTotal = new Label { Text = "Total a Confirmar ($):", Location = new Point(100, 320), Font = new Font("Segoe UI", 12), AutoSize = true };
            ComboBox cmbTotal = new ComboBox
            {
                Location = new Point(300, 315),
                Width = 200,
                Font = new Font("Segoe UI", 12),
                DropDownStyle = ComboBoxStyle.DropDownList,
                ForeColor = Color.Green
            };
            cmbTotal.Items.Add("Primero seleccione un concepto");
            cmbTotal.SelectedIndex = 0;
            panelContenido.Controls.Add(lblTotal);
            panelContenido.Controls.Add(cmbTotal);

            // Llenar ComboBox con impuestos desde el controlador
            var impuestos = controlador.ObtenerImpuestos();
            cmbConcepto.DataSource = impuestos;
            cmbConcepto.DisplayMember = "Nombre_concepto";
            cmbConcepto.ValueMember = "Id_concepto";

            cmbConcepto.SelectedIndexChanged += (s, ev) =>
            {
                cmbMonto.Items.Clear();
                cmbTotal.Items.Clear();

                if (cmbConcepto.SelectedItem is Concepto conceptoSeleccionado)
                {
                    cmbMonto.Items.Add($"Monto Normal: ${conceptoSeleccionado.Monto_normal:F2}");
                    cmbMonto.Items.Add($"Monto Retardo: ${conceptoSeleccionado.Monto_retardo:F2}");
                    cmbMonto.SelectedIndex = 0;

                    cmbTotal.Items.Add($"{conceptoSeleccionado.Monto_normal:F2}");
                    cmbTotal.SelectedIndex = 0;
                }
                else
                {
                    cmbMonto.Items.Add("Primero seleccione un concepto");
                    cmbMonto.SelectedIndex = 0;

                    cmbTotal.Items.Add("Primero seleccione un concepto");
                    cmbTotal.SelectedIndex = 0;
                }
            };

            cmbMonto.SelectionChangeCommitted += (s, ev) =>
            {
                if (cmbMonto.SelectedItem != null)
                {
                    string valor = cmbMonto.SelectedItem.ToString().Split('$')[1];
                    cmbTotal.Items.Clear();
                    cmbTotal.Items.Add(valor);
                    cmbTotal.SelectedIndex = 0;
                }
            };

            // Botón Confirmar
            Button btnConfirmar = new Button
            {
                Text = "Confirmar Registro",
                Location = new Point(300, 380),
                Width = 250,
                Height = 50,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                BackColor = Color.MediumBlue,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnConfirmar.FlatAppearance.BorderSize = 0;
            btnConfirmar.Click += (s, ev) =>
            {
                error.Clear();

                if (string.IsNullOrWhiteSpace(txtVendedor.Text))
                {
                    error.SetError(txtVendedor, "Rellene este campo.");
                    txtVendedor.Focus();
                    return;
                }


                if (cmbConcepto.SelectedItem is Concepto conceptoSeleccionado && cmbTotal.SelectedItem != null)
                {
                    double montoSeleccionado = Convert.ToDouble(cmbTotal.SelectedItem.ToString());
                    controlador.RegistrarPagoAmbulante(
                        txtVendedor.Text,
                        conceptoSeleccionado.Id_concepto,
                        montoSeleccionado,
                        montoSeleccionado
                    );

                    Control controlPadre = this.Parent;

                    while (controlPadre != null && !(controlPadre is FrmPrincipal))
                    {
                        controlPadre = controlPadre.Parent;
                    }

                    FrmPrincipal principal = controlPadre as FrmPrincipal;

                    FrmPagoExitoso frm = new FrmPagoExitoso(principal);
                    frm.ShowDialog();
                }
            };
            panelContenido.Controls.Add(btnConfirmar);
            tarjeta.Controls.Add(panelContenido);
            tarjeta.Controls.Add(panelSuperior);

            panelPrincipal.Controls.Add(tarjeta);

            this.Controls.Clear();
            this.Controls.Add(panelPrincipal);

            txtVendedor.TextChanged += (s, ev) =>
            {
                error.SetError(txtVendedor, "");
            };
        }
    }
}
