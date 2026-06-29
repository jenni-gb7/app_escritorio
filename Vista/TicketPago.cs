using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace WinFormsScc.Vista
{
    public class FrmTicketPago : Form
    {
        string nombre;
        string concepto;
        string monto;
        DateTime fecha;
        string tipo;

        PrintDocument doc = new PrintDocument();

        public FrmTicketPago(string n, string c, string m, DateTime f, string t)
        {
            nombre = n;
            concepto = c;
            monto = m;
            fecha = f;
            tipo = t;

            Load += FrmTicketPago_Load;
            doc.PrintPage += Doc_PrintPage;
        }

        private void FrmTicketPago_Load(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Maximized;

            Button btn = new Button
            {
                Text = "Imprimir",
                Location = new Point(100, 100),
                Size = new Size(200, 50)
            };

            btn.Click += (s, e2) => doc.Print();

            Controls.Add(btn);

            Label lbl = new Label
            {
                Text =
                "TICKET DE PAGO\n\n" +
                "Nombre: " + nombre + "\n" +
                "Concepto: " + concepto + "\n" +
                "Monto: $" + monto + "\n" +
                "Fecha: " + fecha.ToShortDateString() + "\n" +
                "Tipo: " + tipo,
                Location = new Point(100, 200),
                AutoSize = true,
                Font = new Font("Consolas", 12)
            };

            Controls.Add(lbl);
        }

        private void Doc_PrintPage(object sender, PrintPageEventArgs e)
        {
            string texto =
                "=== TICKET DE PAGO ===\n\n" +
                "Nombre: " + nombre + "\n" +
                "Concepto: " + concepto + "\n" +
                "Monto: $" + monto + "\n" +
                "Fecha: " + fecha.ToShortDateString() + "\n" +
                "Tipo: " + tipo;

            e.Graphics.DrawString(texto, new Font("Consolas", 10), Brushes.Black, 50, 50);
        }
    }
}