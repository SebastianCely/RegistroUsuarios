using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RegistroUsuarios.DB;
using RegistroUsuarios.Modelos;

namespace RegistroUsuarios.Servicios
{
    public class UsuarioServicio
    {
        public UsuarioDB usuarioDataBase;
        private List<Usuario> datos;

        public UsuarioServicio() {
            this.usuarioDataBase = new UsuarioDB();
        }
        public void ingresarUsuario(Usuario usuario) {
            UsuarioDB.registrarUsuario(usuario);
        }
        public List<Usuario> obtenerDatos()
        {
            return UsuarioDB.getListadoUsuarios();
        }

        public bool validarUsuarioExistente(string usuario, string contrasenia)
        {
            datos = UsuarioDB.getListadoUsuarios();
            bool existeUsuario = datos.Exists(item => item.nombre == usuario);
            bool existeContrasenia = datos.Exists(item => item.contrasenia == contrasenia);
            if (existeUsuario && existeContrasenia) {
                return true;
            }
            else
            {
                return false;
            }

        }
    }
}
