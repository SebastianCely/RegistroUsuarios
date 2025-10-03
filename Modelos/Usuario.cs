using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RegistroUsuarios.Modelos
{
    public class Usuario
    {
        public string nombre {  get; set; }
        public string correo { get; set; }
        public string contrasenia {  get; set; }

        public Usuario(string nombre, string correo, string contrasenia) {
            this.nombre = nombre;
            this.correo = correo;
            this.contrasenia = contrasenia;
        }
    }
}
