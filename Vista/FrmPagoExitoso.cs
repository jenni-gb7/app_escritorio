using System;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsScc.Vista
{
    public class FrmPagoExitoso : Form
    {
        private FrmPrincipal principal;

        public FrmPagoExitoso(FrmPrincipal frmPrincipal)
        {
            principal = frmPrincipal;
            Inicializar();
        }

        private void Inicializar()
        {
            this.Text = "";
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;
            this.Size = new Size(650, 380);

            Label lblCheck = new Label
            {
                Text = "✓",
                Font = new Font("Segoe UI", 60, FontStyle.Bold),
                ForeColor = Color.LightGreen,
                AutoSize = true,
                Location = new Point(280, 30)
            };

            Label lblTitulo = new Label
            {
                Text = "¡Pago registrado con éxito!",
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(95, 140)
            };

            Label lblSubtitulo = new Label
            {
                Text = "¿Qué acción desea realizar a continuación?",
                Font = new Font("Segoe UI", 12),
                AutoSize = true,
                ForeColor = Color.Gray,
                Location = new Point(130, 200)
            };

            Button btnDashboard = new Button
            {
                Text = "Ir al Dashboard",
                Size = new Size(190, 55),
                Location = new Point(110, 280),
                BackColor = Color.Gainsboro,
                FlatStyle = FlatStyle.Flat
            };

            Button btnTicket = new Button
            {
                Text = "Imprimir Ticket",
                Size = new Size(220, 55),
                Location = new Point(330, 280),
                BackColor = Color.LightSkyBlue,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            btnDashboard.Click += (s, e) =>
            {
                if (principal != null)
                {
                    principal.AbrirFormulario(new Dashboard());
                }

                this.Close();
            };

            btnTicket.Click += (s, e) =>
            {
                MessageBox.Show(
                    "Aquí irá la impresión del ticket.",
                    "Ticket",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            };

            Controls.Add(lblCheck);
            Controls.Add(lblTitulo);
            Controls.Add(lblSubtitulo);
            Controls.Add(btnDashboard);
            Controls.Add(btnTicket);
        }
    }
}