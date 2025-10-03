using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using RegistroUsuarios.Modelos;
using RegistroUsuarios.Servicios;

namespace RegistroUsuarios.Controladores
{
    public class UsuarioControlador
    {
        public UsuarioServicio usuarioServicio;
        public UsuarioControlador() {
            this.usuarioServicio = new UsuarioServicio();
        }
        public void enviarDatos(string nombre, string correo, string contrasenia)
        {
            string hashPass = "";
            hashPass = Hashing.ToSHA256(contrasenia);
            Usuario usuario = new Usuario(nombre, correo, hashPass);
            usuarioServicio.ingresarUsuario(usuario);
        }
        public List<Usuario> obtenerUsuarios()
        {
            return this.usuarioServicio.obtenerDatos();
        }

        public bool iniciarSesion(string nombre, string contrasenia)
        {
            string cifrado = Hashing.ToSHA256(contrasenia);
            return this.usuarioServicio.validarUsuarioExistente(nombre, cifrado);
        }

    }
}
