using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using RegistroUsuarios.Controladores;

namespace RegistroUsuarios.Vistas
{
    public partial class InicioSesion : Form
    {
        UsuarioControlador usuarioControlador;
        public InicioSesion()
        {
            InitializeComponent();
            usuarioControlador = new UsuarioControlador();

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string nombres = txtNombre.Text;
            string contrasenia = txtContrasenia.Text;
            bool condicion = usuarioControlador.iniciarSesion(nombres, contrasenia);
            if (condicion) {
                MessageBox.Show("Existe usuario");
            }
            else
            {
                MessageBox.Show("No existe usuario");
            }

        }
    }
}
