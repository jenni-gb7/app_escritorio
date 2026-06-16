using System;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsScc.Vista
{
    public partial class Impuesto : Form
    {
        public Impuesto()
        {
           
            this.Load += Impuesto_Load;
        }

        private void Impuesto_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.White;

            // Panel central
            Panel panelContenido = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White
            };

            // Título principal
            Label tituloPrincipal = new Label
            {
                Text = "Registrar Pago",
                Location = new Point(100, 40),
                Font = new Font("Segoe UI", 26, FontStyle.Bold),
                ForeColor = Color.Black,
                AutoSize = true
            };
            panelContenido.Controls.Add(tituloPrincipal);

            // Campo: Nombre del Ciudadano
            Label lblCiudadano = new Label
            {
                Text = "Nombre del Ciudadano:",
                Location = new Point(100, 120),
                Font = new Font("Segoe UI", 12, FontStyle.Regular),
                AutoSize = true
            };
            TextBox txtCiudadano = new TextBox
            {
                Location = new Point(350, 115),
                Width = 400,
                Text = "VENDEDOR AMBULANTE / FORÁNEO"
            };
            panelContenido.Controls.Add(lblCiudadano);
            panelContenido.Controls.Add(txtCiudadano);

            // Campo: Nombre del Vendedor / Empresa Externa
            Label lblVendedor = new Label
            {
                Text = "Nombre del Vendedor / Empresa Externa:",
                Location = new Point(100, 170),
                Font = new Font("Segoe UI", 12, FontStyle.Regular),
                AutoSize = true
            };
            TextBox txtVendedor = new TextBox
            {
                Location = new Point(450, 165),
                Width = 400,
                PlaceholderText = "Ingrese el nombre completo del contribuyente"
            };
            panelContenido.Controls.Add(lblVendedor);
            panelContenido.Controls.Add(txtVendedor);

            // Campo: Concepto de Cobro
            Label lblConcepto = new Label
            {
                Text = "Concepto de Cobro:",
                Location = new Point(100, 220),
                Font = new Font("Segoe UI", 12, FontStyle.Regular),
                AutoSize = true
            };
            ComboBox cmbConcepto = new ComboBox
            {
                Location = new Point(300, 215),
                Width = 300,
                Font = new Font("Segoe UI", 12, FontStyle.Regular),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbConcepto.Items.Add("Seleccione concepto...");
            cmbConcepto.Items.Add("Impuesto");
            cmbConcepto.Items.Add("Cooperación");
            cmbConcepto.Items.Add("Servicio");
            cmbConcepto.SelectedIndex = 0;
            panelContenido.Controls.Add(lblConcepto);
            panelContenido.Controls.Add(cmbConcepto);

            // Campo: Monto de Concepto
            Label lblMonto = new Label
            {
                Text = "Monto de Concepto:",
                Location = new Point(100, 270),
                Font = new Font("Segoe UI", 12, FontStyle.Regular),
                AutoSize = true
            };
            TextBox txtMonto = new TextBox
            {
                Location = new Point(300, 265),
                Width = 200,
                Text = "Primero seleccione un concepto"
            };
            panelContenido.Controls.Add(lblMonto);
            panelContenido.Controls.Add(txtMonto);

            // Campo: Total a Confirmar
            Label lblTotal = new Label
            {
                Text = "Total a Confirmar ($):",
                Location = new Point(100, 320),
                Font = new Font("Segoe UI", 12, FontStyle.Regular),
                AutoSize = true
            };
            TextBox txtTotal = new TextBox
            {
                Location = new Point(300, 315),
                Width = 200
            };
            panelContenido.Controls.Add(lblTotal);
            panelContenido.Controls.Add(txtTotal);

            // Botón Confirmar
            Button btnConfirmar = new Button
            {
                Text = "Confirmar Registro",
                Location = new Point(100, 380),
                Width = 200,
                Height = 45,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                BackColor = Color.MediumBlue,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnConfirmar.FlatAppearance.BorderSize = 0;
            btnConfirmar.Click += (s, ev) =>
            {
                MessageBox.Show($"Registro confirmado:\nCiudadano: {txtCiudadano.Text}\nVendedor: {txtVendedor.Text}\nConcepto: {cmbConcepto.SelectedItem}\nMonto: {txtMonto.Text}\nTotal: {txtTotal.Text}",
                                "Confirmación",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
            };
            panelContenido.Controls.Add(btnConfirmar);

            // Agregar todo al formulario
            this.Controls.Add(panelContenido);
        }
    }
}
