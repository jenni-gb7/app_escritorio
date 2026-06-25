using System;
using System.Windows.Forms;
using WinFormsScc.Dao;

namespace WinFormsScc.Configuracion
{
    public class FrmRegistrarUsuarios : Form
    {
        private TextBox txtUsuario;
        private TextBox txtPassword;
        private TextBox txtRol;
        private Button btnGuardar;

        public FrmRegistrarUsuarios()
        {
            Text = "Registrar Usuario";
            Width = 400;
            Height = 250;

            txtUsuario = new TextBox { PlaceholderText = "Usuario", Top = 20, Left = 20, Width = 200 };
            txtPassword = new TextBox { PlaceholderText = "Contraseña", Top = 60, Left = 20, Width = 200, UseSystemPasswordChar = true };
            txtRol = new TextBox { PlaceholderText = "Rol", Top = 100, Left = 20, Width = 200 };
            btnGuardar = new Button { Text = "Guardar", Top = 140, Left = 20 };

            btnGuardar.Click += (s, e) =>
            {
                UsuarioDAO dao = new UsuarioDAO();
                int id = dao.Registrar(txtUsuario.Text, txtPassword.Text, txtRol.Text);
                MessageBox.Show(id > 0 ? "Usuario registrado correctamente" : "Error al registrar");
            };

            Controls.Add(txtUsuario);
            Controls.Add(txtPassword);
            Controls.Add(txtRol);
            Controls.Add(btnGuardar);
        }
    }
}
