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
    public partial class EliminarUsuario : Form
    {
        DataTable table;
        public EliminarUsuario()
        {
            InitializeComponent();
        }

        private void EliminarUsuario_Load(object sender, EventArgs e)
        {
            AccesoProceso accesoProceso = new AccesoProceso();
            accesoProceso.Abrir();
            SqlCommand command = accesoProceso.CrearComandoProcedimiento("seleccionarUsuariosActivos");
            SqlDataAdapter sd = new SqlDataAdapter(command);
            DataTable dt = new DataTable();
            sd.Fill(dt);
            dGVUsuarios.DataSource = dt;
            table = dt;
            accesoProceso.Cerrar();
        }

        private void dGVUsuarios_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }
            idLabel.Text= dGVUsuarios.Rows[e.RowIndex].Cells[0].Value.ToString();
            nomYAPeLabel.Text= dGVUsuarios.Rows[e.RowIndex].Cells[1].Value.ToString();
            emailLabel.Text = dGVUsuarios.Rows[e.RowIndex].Cells[2].Value.ToString();
            usuarioLabel.Text = dGVUsuarios.Rows[e.RowIndex].Cells[3].Value.ToString();
            contraseñaLabel.Text = dGVUsuarios.Rows[e.RowIndex].Cells[4].Value.ToString();
            eliminarButton.Enabled = true;
            eliminarButton.Visible = true;

        }

        private void nomYAPeLabel_Click(object sender, EventArgs e)
        {

        }

        private void usuarioLabel_Click(object sender, EventArgs e)
        {

        }

        private void eliminarButton_Click(object sender, EventArgs e)
        {
            
            try {
                AccesoProceso accesoProceso = new AccesoProceso();
                accesoProceso.Abrir();
                int id=int.Parse(idLabel.Text);
                SqlParameter parametro= accesoProceso.CrearParametro("@ID",id);
                SqlDataReader lector = accesoProceso.Leer("eliminarUsuario", parametro);
                MessageBox.Show("El usuario ha sido eliminado");
                Refresh();
            }
            catch {
                MessageBox.Show("Error!");
            }   
        }

        private void Refresh()
        {
            AccesoProceso accesoProceso = new AccesoProceso();
            accesoProceso.Abrir();
            SqlCommand command = accesoProceso.CrearComandoProcedimiento("seleccionarUsuariosActivos");
            SqlDataAdapter sd = new SqlDataAdapter(command);
            DataTable dt = new DataTable();
            sd.Fill(dt);
            dGVUsuarios.DataSource = dt;
            table = dt;
            accesoProceso.Cerrar();
        }

        private void filterTB_TextChanged(object sender, EventArgs e)
        {
            DataView dv = table.DefaultView;
            dv.RowFilter = "NomYApe LIKE '" + filterTB.Text + "%'";
            dGVUsuarios.DataSource = dv;
        }
    }
}
