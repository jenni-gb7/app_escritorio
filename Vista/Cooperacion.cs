using System;
using System.Drawing;
using System.Windows.Forms;
using WinFormsScc.Controlador;
using WinFormsScc.Modelo;
using System.Collections.Generic;

namespace WinFormsScc.Vista
{
    public partial class Cooperacion : Form
    {
        private readonly CiudadanoControlador ciudadanoControlador = new CiudadanoControlador();
        private readonly PagoControlador pagoControlador = new PagoControlador();
        ErrorProvider error = new ErrorProvider();
        public Cooperacion()
        {
            this.Load += Cooperacion_Load;
        }

        private void Cooperacion_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.White;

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

            // BOTÓN COOPERACIÓN
            Button btnCooperacion = new Button
            {
                Text = "COOPERACIÓN",
                Size = new Size(160, 40),
                Location = new Point(970, 20),
                BackColor = Color.RoyalBlue,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };

            btnCooperacion.FlatAppearance.BorderSize = 0;

            panelSuperior.Controls.Add(btnRegresar);
            panelSuperior.Controls.Add(tituloPrincipal);
            panelSuperior.Controls.Add(btnCooperacion);


            Panel panelContenido = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White
            };

            // Nombre del Ciudadano con autocompletado
            Label lblCiudadano = new Label { Text = "Nombre del Ciudadano:", Location = new Point(100, 120), Font = new Font("Segoe UI", 12), AutoSize = true };
            TextBox txtCiudadano = new TextBox
            {
                Location = new Point(350, 115),
                Width = 400,
                PlaceholderText = "Escriba el nombre del Ciudadano",
                AutoCompleteMode = AutoCompleteMode.SuggestAppend,
                AutoCompleteSource = AutoCompleteSource.CustomSource
            };
            panelContenido.Controls.Add(lblCiudadano);
            panelContenido.Controls.Add(txtCiudadano);

            // Concepto de Cobro
            Label lblConcepto = new Label { Text = "Concepto de Cobro:", Location = new Point(100, 170), Font = new Font("Segoe UI", 12), AutoSize = true };
            ComboBox cmbConcepto = new ComboBox
            {
                Location = new Point(350, 165),
                Width = 300,
                Font = new Font("Segoe UI", 12),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            panelContenido.Controls.Add(lblConcepto);
            panelContenido.Controls.Add(cmbConcepto);

            Label lblVigencia = new Label
            {
                Location = new Point(350, 205),
                AutoSize = true,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.Green
            };

            panelContenido.Controls.Add(lblVigencia);

            // Monto de Concepto
            Label lblMontoTitulo = new Label { Text = "Monto de Concepto:", Location = new Point(100, 230), Font = new Font("Segoe UI", 12), AutoSize = true };
            ComboBox cmbMonto = new ComboBox
            {
                Location = new Point(350, 225),
                Width = 200,
                Font = new Font("Segoe UI", 12),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbMonto.Items.Add("Primero seleccione un concepto");
            cmbMonto.SelectedIndex = 0;
            panelContenido.Controls.Add(lblMontoTitulo);
            panelContenido.Controls.Add(cmbMonto);

            // Total a Confirmar
            Label lblTotalTitulo = new Label { Text = "Total a Confirmar ($):", Location = new Point(100, 280), Font = new Font("Segoe UI", 12), AutoSize = true };
            ComboBox cmbTotal = new ComboBox
            {
                Location = new Point(350, 275),
                Width = 200,
                Font = new Font("Segoe UI", 12),
                DropDownStyle = ComboBoxStyle.DropDownList,
                ForeColor = Color.Green
            };
            cmbTotal.Items.Add("Primero seleccione un concepto");
            cmbTotal.SelectedIndex = 0;
            panelContenido.Controls.Add(lblTotalTitulo);
            panelContenido.Controls.Add(cmbTotal);

            // Botón Confirmar
            Button btnConfirmar = new Button
            {
                Text = "Confirmar Registro",
                Location = new Point(350, 330),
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

                if (string.IsNullOrWhiteSpace(txtCiudadano.Text))
                {
                    error.SetError(txtCiudadano, "Rellene este campo");
                    txtCiudadano.Focus();
                    return;
                }

                var ciudadano = ciudadanoControlador.ObtenerPorNombre(txtCiudadano.Text.Trim());

               

                if (ciudadano == null)
                {
                    MessageBox.Show("Seleccione un usuario válido. El nombre no existe en la base de datos.",
                                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;

                }

                if (cmbConcepto.SelectedItem is Concepto conceptoSeleccionado && cmbTotal.SelectedItem != null)
                {
                    double montoSeleccionado = Convert.ToDouble(cmbTotal.SelectedItem.ToString().Replace("$", ""));

                    bool registrado = pagoControlador.RegistrarPago(
                    ciudadano.Id_ciudadano,
                    conceptoSeleccionado.Id_concepto,
                    montoSeleccionado,
                    ciudadano.Nombre
                );

                    if (!registrado)
                    {
                        MessageBox.Show(
                            "Este ciudadano ya realizó el pago de este concepto.",
                            "Pago duplicado",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);

                        return;
                    }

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

            // Cargar conceptos desde el controlador de cooperaciones
            var cooperaciones = new CooperacionControlador().ObtenerCooperaciones();
            cooperaciones.Insert(0, new Concepto { Id_concepto = 0, Nombre_concepto = "Seleccione concepto..." });

            cmbConcepto.DataSource = cooperaciones;
            cmbConcepto.DisplayMember = "Nombre_concepto";
            cmbConcepto.ValueMember = "Id_concepto";

            // Evento al seleccionar concepto
            cmbConcepto.SelectedIndexChanged += (s, ev) =>
            {
                cmbMonto.Items.Clear();
                cmbTotal.Items.Clear();

                if (cmbConcepto.SelectedItem is Concepto c &&
                    c.Id_concepto != 0)
                {
                    double montoAplicado;

                    if (c.Fecha_limite.HasValue)
                    {
                        if (DateTime.Today <= c.Fecha_limite.Value.Date)
                        {
                            lblVigencia.Text =
                                $"✓ Vigente hasta el {c.Fecha_limite.Value:dd 'de' MMMM 'de' yyyy}. Tarifa aplicada: NORMAL.";

                            lblVigencia.ForeColor = Color.Green;

                            montoAplicado = c.Monto_normal;

                            cmbMonto.Items.Add(
                                $"Monto Normal: ${c.Monto_normal:N2}");
                        }
                        else
                        {
                            lblVigencia.Text =
                                $"⚠ Vencido el {c.Fecha_limite.Value:dd 'de' MMMM 'de' yyyy}. Tarifa aplicada: TARDÍA.";

                            lblVigencia.ForeColor = Color.Red;

                            montoAplicado = c.Monto_retardo;

                            cmbMonto.Items.Add(
                                $"Monto Retardo: ${c.Monto_retardo:N2}");
                        }
                    }
                    else
                    {
                        lblVigencia.Text =
                            "Sin fecha límite definida.";

                        lblVigencia.ForeColor =
                            Color.Black;

                        montoAplicado =
                            c.Monto_normal;

                        cmbMonto.Items.Add(
                            $"Monto Normal: ${c.Monto_normal:N2}");
                    }

                    cmbMonto.SelectedIndex = 0;

                    cmbTotal.Items.Add(
                        montoAplicado.ToString("N2"));

                    cmbTotal.SelectedIndex = 0;
                }
                else
                {
                    lblVigencia.Text = "";

                    cmbMonto.Items.Add(
                        "Primero seleccione un concepto");

                    cmbMonto.SelectedIndex = 0;

                    cmbTotal.Items.Add(
                        "Primero seleccione un concepto");

                    cmbTotal.SelectedIndex = 0;
                }
            };

            // Evento al cambiar monto → actualizar total
            cmbMonto.SelectedIndexChanged += (s, ev) =>
            {
                if (cmbMonto.SelectedItem != null && cmbMonto.SelectedItem.ToString().Contains("$"))
                {
                    string valor = cmbMonto.SelectedItem.ToString().Split('$')[1];
                    cmbTotal.Items.Clear();
                    cmbTotal.Items.Add(valor);
                    cmbTotal.SelectedIndex = 0;
                }
            };

            // Autocompletado dinámico de ciudadanos
            txtCiudadano.TextChanged += (s, ev) =>
            {
                error.SetError(txtCiudadano, "");

                AutoCompleteStringCollection nombres = new AutoCompleteStringCollection();
                List<string> lista = ciudadanoControlador.ListarPorInicial(txtCiudadano.Text.Trim());
                nombres.AddRange(lista.ToArray());
                txtCiudadano.AutoCompleteCustomSource = nombres;
            };
        }
    }
}
