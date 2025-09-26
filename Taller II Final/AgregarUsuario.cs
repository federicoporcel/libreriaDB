using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Taller_II_Final
{
    public partial class AgregarUsuario : Form
    {

        bool tipoFlag = false;
        
        List<(int id, string descripcion)> tuplas = new List<(int, string)> ();
        int auxTipoDeUsuario = 0;
        public AgregarUsuario() {
            InitializeComponent();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void AgregarUsuario_Load(object sender, EventArgs e)
        {
            AccesoProceso accesoProceso = new AccesoProceso();
            accesoProceso.Abrir();
            SqlDataReader lector = accesoProceso.LeerProcedimiento("seleccionarTiposDeUsuarios");
            (int tipoDeUsuarioID, string tipoDeUsuarioDescripcion) tuple = (0, "");
            while (lector.Read())
            {
                tuple.tipoDeUsuarioID = Convert.ToInt32(lector["tipoDeUsuarioID"]);
                tuple.tipoDeUsuarioDescripcion = (lector["Descripcion"].ToString());
                tuplas.Add(tuple);
            }
            int i = 0;
            while (i < tuplas.Count)
            {
                rolesCB.Items.Add(tuplas[i].descripcion);
                i++;
            }
            lector.Close();

            accesoProceso.Cerrar();
            Console.WriteLine(gBAgregarUsuario.Controls[i].Tag);
            Console.WriteLine(rolesCB.SelectedIndex.ToString());
            
        }

        private void cargarUsuarioButton_Click(object sender, EventArgs e)
        {
            AccesoProceso accesoProceso = new AccesoProceso();
            accesoProceso.Abrir();
            List<SqlParameter> parameters = new List<SqlParameter>();
            
        }

        private void cargarUsuarioButton_Click_1(object sender, EventArgs e)
        {
            Console.WriteLine(tipoFlag);
            if (pasarControl() == false)
            {
                return;
            }
            if (rolesCB.SelectedIndex >= 0) 
            { 
            Console.WriteLine(rolesCB.SelectedIndex.ToString());
            AccesoProceso accesoProceso = new AccesoProceso();
            accesoProceso.Abrir();
            List<SqlParameter> parameters= new List<SqlParameter>();
            for (int i = 0; i < gBAgregarUsuario.Controls.Count; i++)
            {
                if (gBAgregarUsuario.Controls[i].GetType() == typeof(System.Windows.Forms.TextBox) && gBAgregarUsuario.Controls[i].Name!= repetirContraseñaTB.Name)
                {
                    Console.WriteLine(gBAgregarUsuario.Controls[i].Tag.ToString());
                    Console.WriteLine("5 palabras: crack");
                    parameters.Add(accesoProceso.CrearParametro(gBAgregarUsuario.Controls[i].Tag.ToString(), gBAgregarUsuario.Controls[i].Text));
                }
            }
            int idACargar = tuplas[rolesCB.SelectedIndex].id;
            parameters.Add(accesoProceso.CrearParametro(rolesCB.Tag.ToString(),  idACargar));

            accesoProceso.Leer("insertarUsuario", parameters);
                MessageBox.Show("Usuario Cargado");
        }
            else
            {
                MessageBox.Show("Error.");
            }
        }

        public bool pasarControl()
        {
            if (tbNomYApe.Text=="")
            {
                MessageBox.Show("Inserte Nombre y Apellido");
                return false;
            }
            if (tbEmail.Text == "")
            {
                MessageBox.Show("Inserte email");
                return false;
            }
            if (tbUsuario.Text == "")
            {
                MessageBox.Show("Inserte Nombre de Usuario");
                return false;
            }
            if (tbContraseña.Text == "")
            {
                MessageBox.Show("Inserte Contraseña.");
                return false;
            }

            if (tbContraseña.Text != repetirContraseñaTB.Text)
            {
                MessageBox.Show("Los campos Contraseña y Repetir Contraseña no coinciden.");
                return false;
            }

            if (tipoFlag == false)
            {
                MessageBox.Show("Seleccione el tipo de usuario.");
                return false;
            }
            if (confirmarUsuarioUnico() == false)
            {
                MessageBox.Show("El usuario ya existe");
                return false;
            }

            return true;
        }

        private void rolesCB_SelectedIndexChanged(object sender, EventArgs e)
        {
           // Console.WriteLine("hola");
            tipoFlag = true;
        }

        private void gBAgregarUsuario_Enter(object sender, EventArgs e)
        {

        }

        private bool confirmarUsuarioUnico()
        {
            AccesoProceso accesoProceso = new AccesoProceso();
            accesoProceso.Abrir();
            SqlDataReader lector = accesoProceso.Leer("seleccionarUsuariosActivos");
            while (lector.Read())
            {
                if (lector["Usuario"].ToString() == tbUsuario.Text)
                {
                    accesoProceso.Cerrar();
                    return false;
                    
                }
            }
            

            accesoProceso.Cerrar();
            return true;
        }

    }
}
