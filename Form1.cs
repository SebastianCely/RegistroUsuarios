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
using RegistroUsuarios.Modelos;
using RegistroUsuarios.Vistas;

namespace RegistroUsuarios
{
    public partial class Form1 : Form
    {
        UsuarioControlador usuarioControlador;
        private List<Usuario> datos;

        public Form1()
        {
            InitializeComponent();
            usuarioControlador = new UsuarioControlador();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(txtNombre.Text == "")
            {
                MessageBox.Show("El campo Nombre debe ser obligatorio");
            }
            if (!chkPolitica.Checked) {
                MessageBox.Show("Debe aceptar la política de tratamiento de datos personales");
            }
            string nombre = txtNombre.Text;
            string correo = txtCorreo.Text;
            string clave = txtPassword.Text;
            Usuario info = new Usuario(nombre, correo, clave);
            usuarioControlador.enviarDatos(nombre, correo, clave);
            datos = usuarioControlador.obtenerUsuarios();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            InicioSesion formInicioSesion = new InicioSesion();
            formInicioSesion.Show();
        }
    }
}
