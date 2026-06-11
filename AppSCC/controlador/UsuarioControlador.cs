using AppSCC.Dao;
using AppSCC.modelo;

namespace AppSCC.controlador
{
    public class UsuarioControlador
    {
        private readonly UsuarioDAO dao = new UsuarioDAO();

        public bool Login(string usuario, string contraseña)
        {
            Usuario u = dao.ValidarLogin(usuario, contraseña);
            return u != null;
        }
    }
}
