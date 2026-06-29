using System;
using System.Drawing;
using System.Windows.Forms;
using WinFormsScc.Modelo;

public partial class EditarConceptoForm : Form
{
    public Concepto ConceptoEditado { get; private set; }

    private TextBox txtNombre;
    private TextBox txtNormal;
    private TextBox txtRetardo;
    private DateTimePicker dtpFecha;
    private Button btnGuardar;
    private ComboBox cmbTipo;

    public EditarConceptoForm(Concepto c)
    {
        if (c == null)
        {
            MessageBox.Show("Concepto inválido");
            this.Close();
            return;
        }

        ConceptoEditado = new Concepto
        {
            Id_concepto = c.Id_concepto,
            Nombre_concepto = c.Nombre_concepto,
            Monto_normal = c.Monto_normal,
            Monto_retardo = c.Monto_retardo,
            Fecha_limite = c.Fecha_limite,
            Tipo_concepto = c.Tipo_concepto ?? "COOPERACION"
        };

        InicializarUI();
        CargarDatos();
    }

    private void InicializarUI()
    {
        

        this.Size = new Size(400, 320);
        this.StartPosition = FormStartPosition.CenterParent;
        this.Text = "Editar Concepto";

        txtNombre = new TextBox { Location = new Point(20, 20), Width = 300 };
        txtNormal = new TextBox { Location = new Point(20, 60), Width = 300 };
        txtRetardo = new TextBox { Location = new Point(20, 100), Width = 300 };

        cmbTipo = new ComboBox
        {
            Location = new Point(20, 140),
            Width = 300,
            DropDownStyle = ComboBoxStyle.DropDownList
        };

        cmbTipo.Items.Add("COOPERACION");
        cmbTipo.Items.Add("SERVICIO");
        cmbTipo.Items.Add("IMPUESTO");

        dtpFecha = new DateTimePicker
        {
            Location = new Point(20, 180),
            Width = 300,
            Format = DateTimePickerFormat.Short
        };

        btnGuardar = new Button
        {
            Text = "Guardar",
            Location = new Point(20, 230),
            Width = 120
        };

        btnGuardar.Click += BtnGuardar_Click;

        Controls.AddRange(new Control[]
        {
            txtNombre, txtNormal, txtRetardo, cmbTipo, dtpFecha, btnGuardar
        });
    }

    private void CargarDatos()
    {
        txtNombre.Text = ConceptoEditado.Nombre_concepto;
        txtNormal.Text = ConceptoEditado.Monto_normal.ToString();
        txtRetardo.Text = ConceptoEditado.Monto_retardo.ToString();

        cmbTipo.SelectedItem = ConceptoEditado.Tipo_concepto ?? "COOPERACION";

        if (ConceptoEditado.Fecha_limite.HasValue)
            dtpFecha.Value = ConceptoEditado.Fecha_limite.Value;
    }

    private void BtnGuardar_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtNombre.Text))
        {
            MessageBox.Show("Nombre requerido");
            return;
        }

        if (!double.TryParse(txtNormal.Text, out double normal) ||
            !double.TryParse(txtRetardo.Text, out double retardo))
        {
            MessageBox.Show("Valores numéricos inválidos");
            return;
        }

        ConceptoEditado.Nombre_concepto = txtNombre.Text;
        ConceptoEditado.Monto_normal = normal;
        ConceptoEditado.Monto_retardo = retardo;
        ConceptoEditado.Fecha_limite = dtpFecha.Value;
        ConceptoEditado.Tipo_concepto = cmbTipo.SelectedItem?.ToString() ?? "COOPERACION";

        DialogResult = DialogResult.OK;
        Close();
    }
}