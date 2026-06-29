using System;
using System.Drawing;
using System.Windows.Forms;
using WinFormsScc.Modelo;

public partial class AgregarConceptoForm : Form
{
    public Concepto NuevoConcepto { get; private set; }

    private TextBox txtNombre;
    private TextBox txtNormal;
    private TextBox txtRetardo;
    private DateTimePicker dtpFecha;
    private ComboBox cmbTipo;
    private Button btnGuardar;

    public AgregarConceptoForm()
    {
        NuevoConcepto = new Concepto();

        InicializarUI();
    }

    private void InicializarUI()
    {
        

        this.Size = new Size(400, 320);
        this.StartPosition = FormStartPosition.CenterParent;
        this.Text = "Agregar Concepto";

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
        cmbTipo.SelectedIndex = 0;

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

        NuevoConcepto.Nombre_concepto = txtNombre.Text;
        NuevoConcepto.Monto_normal = normal;
        NuevoConcepto.Monto_retardo = retardo;
        NuevoConcepto.Fecha_limite = dtpFecha.Value;
        NuevoConcepto.Tipo_concepto = cmbTipo.SelectedItem.ToString();

        DialogResult = DialogResult.OK;
        Close();
    }
}