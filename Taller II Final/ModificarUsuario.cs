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
    public partial class ModificarUsuario : Form
    {
        private int id=-1;
        List<(int id, string descripcion)> tuplas = new List<(int, string)>();
        private DataTable table;

        public ModificarUsuario()
        {
            InitializeComponent();
        }

        private void ModificarUsuario_Load(object sender, EventArgs e)
        {
            AccesoProceso accesoProceso = new AccesoProceso();
            accesoProceso.Abrir();
            SqlCommand command = accesoProceso.CrearComandoProcedimiento("seleccionarUsuariosActivos");
            SqlDataAdapter sd = new SqlDataAdapter(command);
            DataTable dt = new DataTable();
            sd.Fill(dt);
            dGVUsuarios.DataSource = dt;
            table = dt;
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
                tipoDeUsuariosCB.Items.Add(tuplas[i].id  +"."+ tuplas[i].descripcion);
                i++;
            }
            accesoProceso.Cerrar();

        }

        private void dGVUsuarios_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }
            id = int.Parse( dGVUsuarios.Rows[e.RowIndex].Cells[0].Value.ToString());
            label1.Text=id.ToString();
            nomYApeTB.Text= dGVUsuarios.Rows[e.RowIndex].Cells[1].Value.ToString();
            emailTB.Text= dGVUsuarios.Rows[e.RowIndex].Cells[2].Value.ToString();
            usuarioTB.Text= dGVUsuarios.Rows[e.RowIndex].Cells[3].Value.ToString();
            contraseñaTB.Text= dGVUsuarios.Rows[e.RowIndex].Cells[4].Value.ToString();
            //tipoDeUsuariosCB.SelectedIndex= Convert.ToInt32( dGVUsuarios.Rows[e.RowIndex].Cells[5].Value);
            tipoDeUsuariosCB.SelectedIndex = buscarNumero(Convert.ToInt32(dGVUsuarios.Rows[e.RowIndex].Cells[5].Value));
            modificarButton.Visible=true;
            modificarButton.Enabled=true;
        }

        private void contraseñaLabel_Click(object sender, EventArgs e)
        {

        }

        private void usuarioLabel_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

            if (pasarControl()==false){
                return;
            }

            //Agregar más controles
            if (tipoDeUsuariosCB.SelectedIndex > 0)
            {
                AccesoProceso accesoProceso = new AccesoProceso();
                accesoProceso.Abrir();
                List<SqlParameter> parameters = new List<SqlParameter>();
                parameters.Add(accesoProceso.CrearParametro("@usuarioID", id));
                for (int i = 0; i < gBModificarUsuario.Controls.Count; i++)
                {
                    if (gBModificarUsuario.Controls[i].GetType() == typeof(System.Windows.Forms.TextBox)&& gBModificarUsuario.Controls[i].Name!= "filterTB")
                    {
                        Console.WriteLine(gBModificarUsuario.Controls[i].Tag.ToString());
                        Console.WriteLine("5 palabras: crack");
                        parameters.Add(accesoProceso.CrearParametro(gBModificarUsuario.Controls[i].Tag.ToString(), gBModificarUsuario.Controls[i].Text));
                    }
                }
                int idACargar = tuplas[tipoDeUsuariosCB.SelectedIndex].id;
                parameters.Add(accesoProceso.CrearParametro(tipoDeUsuariosCB.Tag.ToString(), idACargar));
                accesoProceso.Leer("modificarUsuario", parameters);
                MessageBox.Show("Usuario Modificado");
                refresh();
            }   
            else
            {
                MessageBox.Show("Ingrese un tipo de Usuario.");
            }

        }
        public bool pasarControl()
        {
            if (nomYApeTB.Text == "")
            {
                MessageBox.Show("Inserte Nombre y Apellido");

                return false;
            }
            if (usuarioTB.Text == "")
            {
                MessageBox.Show("Inserte usuario");
                return false;
            }

            if (emailTB.Text == "")
            {
                MessageBox.Show("Inserte email.");
                return false;
            }

            if (contraseñaTB.Text == "")
            {
                MessageBox.Show("Inserte Contraseña.");
                return false;

            }
            return true;
        }

        private void refresh()
        {

            id = 1;
            tuplas = new List<(int id, string descripcion)>();
            AccesoProceso accesoProceso = new AccesoProceso();
            accesoProceso.Abrir();
            SqlCommand command = accesoProceso.CrearComandoProcedimiento("seleccionarUsuariosActivos");
            SqlDataAdapter sd = new SqlDataAdapter(command);
            DataTable dt = new DataTable();
            sd.Fill(dt);
            
            dGVUsuarios.DataSource = dt;
            table = dt;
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
                tipoDeUsuariosCB.Items.Add(tuplas[i].descripcion);
                i++;
            }
            accesoProceso.Cerrar();
        }

        private void filterTB_TextChanged(object sender, EventArgs e)
        {
            DataView dv = table.DefaultView;
            dv.RowFilter="NomYApe LIKE '"+filterTB.Text+"%'";
            dGVUsuarios.DataSource= dv;
        }

        private void gBModificarUsuario_Enter(object sender, EventArgs e)
        {

        }

        private int buscarNumero(int idABuscar)
        {
            for (int i = 0; i < tuplas.Count; i++) 
                {
                if (tuplas[i].id == idABuscar)
                {
                    return i;
                }
                }
            return 0;
        }

    }
}
