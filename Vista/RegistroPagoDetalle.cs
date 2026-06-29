using System;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsScc.Vista
{
    public class RegistroPagoDetalle : Form
    {
        private string tipo;

        TextBox txtNombre;
        TextBox txtConcepto;
        TextBox txtMonto;
        DateTimePicker dtpFecha;

        public RegistroPagoDetalle(string tipoPago)
        {
            tipo = tipoPago;
            Load += RegistroPagoDetalle_Load;
        }

        private void RegistroPagoDetalle_Load(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Maximized;

            Label lblTipo = new Label
            {
                Text = "Tipo: " + tipo,
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                Location = new Point(100, 50),
                AutoSize = true
            };

            Controls.Add(lblTipo);

            txtNombre = CrearBox("Nombre", 120);
            txtConcepto = CrearBox("Concepto", 180);
            txtMonto = CrearBox("Monto", 240);

            dtpFecha = new DateTimePicker
            {
                Location = new Point(100, 300),
                Width = 200
            };

            Button btn = new Button
            {
                Text = "Generar Ticket",
                Location = new Point(100, 360),
                Size = new Size(200, 50)
            };

            btn.Click += Btn_Click;

            Controls.Add(txtNombre);
            Controls.Add(txtConcepto);
            Controls.Add(txtMonto);
            Controls.Add(dtpFecha);
            Controls.Add(btn);
        }

        private TextBox CrearBox(string placeholder, int y)
        {
            return new TextBox
            {
                PlaceholderText = placeholder,
                Location = new Point(100, y),
                Width = 250
            };
        }

        private void Btn_Click(object sender, EventArgs e)
        {
            FrmPrincipal principal = this.ParentForm as FrmPrincipal;

            if (principal != null)
            {
                principal.AbrirFormulario(
                    new FrmTicketPago(
                        txtNombre.Text,
                        txtConcepto.Text,
                        txtMonto.Text,
                        dtpFecha.Value,
                        tipo
                    )
                );
            }
        }
    }
}