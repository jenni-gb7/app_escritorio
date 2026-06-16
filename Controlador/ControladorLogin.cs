using WinFormsScc.Modelo;
using WinFormsScc.DAO;
using WinFormsScc.Configuracion;

namespace WinFormsScc.Controlador
{
    internal class ControladorLogin
    {
        private readonly UsuarioDAO dao;

        public ControladorLogin()
        {
            dao = new UsuarioDAO();
        }

        public bool IniciarSesion(string username, string password)
        {
            Usuario u = dao.Validar(username, password);

            if (u != null && !string.IsNullOrEmpty(u.Username))
            {
                Sesion.UsuarioActual = u;
                return true;
            }
            return false;
        }

        public void CerrarSesion()
        {
            Sesion.UsuarioActual = null;
        }

        public bool TieneAcceso(string rolRequerido = null)
        {
            if (Sesion.UsuarioActual == null)
                return false;

            if (!string.IsNullOrEmpty(rolRequerido))
                return Sesion.UsuarioActual.Rol.Equals(rolRequerido, StringComparison.OrdinalIgnoreCase);

            return true;
        }
    }
}
