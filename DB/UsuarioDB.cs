using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using RegistroUsuarios.Modelos;

namespace RegistroUsuarios.DB
{
    public class UsuarioDB
    {
        private static List<Usuario> listadoUsuarios = new List<Usuario>();
        static UsuarioDB() {
            listadoUsuarios.Add(new Usuario("juan", "juanes@hotmail.com", "dsdsddsd"));
        }
        public static bool registrarUsuario(Usuario usuario) {
            bool resultado = false;
            try
            {
                listadoUsuarios.Add(usuario);
                MessageBox.Show("Usuario Registrado");
                resultado = true;
            }
            catch (Exception ex) {
                Console.WriteLine("Error al registrar al usuario:" + ex.Message);
                resultado = false;
            }
            return resultado;
        }
        public static List<Usuario> getListadoUsuarios()
        {
            return listadoUsuarios;
        }

    }
}
