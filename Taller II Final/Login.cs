using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Taller_II_Final
{
    public partial class login : Form
    {
        public static login Instance;
        public login() {
            InitializeComponent();
            Instance = this;
        }

        private void loginButton_Click(object sender, EventArgs e) {
            Acceso acceso = new Acceso();
            acceso.Abrir();

            SqlDataReader lector = acceso.Leer("Select * from USUARIOS");            
            while (lector.Read()) {

                if (tBUsuario.Text == lector["Usuario"].ToString() && tBContraseña.Text == lector["Contraseña"].ToString() && Convert.ToUInt32( lector["alta"])==1)
                    
            {

                    Console.WriteLine(lector["Usuario"].ToString());
                    Console.WriteLine(lector["tipoDeUsuarioFK"].ToString());
                    int reference = 0;
                    Usuario user = new Usuario();
                    try
                    {
                        user = new Usuario(int.Parse(lector["UsuarioID"].ToString()), lector["NomYApe"].ToString(), lector["email"].ToString(), lector["Usuario"].ToString(), lector["Contraseña"].ToString(), Int32.Parse(lector["tipoDeUsuarioFK"].ToString()));
                        Menu myMenu = new Menu();
                        myMenu.usuario = user;
                        //myMenu.usuario
                        myMenu.Show();
                        
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: "+ ex.Message);
                    }
                    return;
            }


                //acceso.Cerrar();
                

            }
            MessageBox.Show("Usuario o contraseña incorrectos.");

            acceso.Cerrar();
        }

        private void login_Load(object sender, EventArgs e)
        {

        }

        private void tituloLabel_Click(object sender, EventArgs e)
        {

        }
    }
}
