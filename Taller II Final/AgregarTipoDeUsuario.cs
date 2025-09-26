using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Linq.Expressions;

namespace Taller_II_Final
{
    public partial class AgregarTipoDeUsuario : Form
    {
        public AgregarTipoDeUsuario()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void checkedListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void AgregarTipoDeUsuario_Load(object sender, EventArgs e)
        {

        }

        private void agregarButton_Click(object sender, EventArgs e)
        {
            if (pasarControl() == false)
            {
                return;
            }
            AccesoProceso accesoProceso = new AccesoProceso();
            accesoProceso.Abrir();
           // accesoProceso.IniciarTransaccion();
            /*  SqlTransaction transaction;
              transaction = accesoProceso.conexion.BeginTransaction();
              accesoProceso.transaction = transaction;
              try
              {*/
            try
            {

                SqlParameter parametro = accesoProceso.CrearParametro("@Descripcion", descripcionLabel.Text);
                SqlDataReader lector = accesoProceso.Leer("insertarTipoDeUsuario", parametro);
                lector.Close();
                int idTipoDeUsuarioAAgregar = 0;
                SqlDataReader reader = accesoProceso.LeerProcedimiento("obtenerUltimoTipoDeUsuario");
                while (reader.Read())
                {
                    idTipoDeUsuarioAAgregar = Convert.ToInt32(reader["ID"]);
                }

                reader.Close();


                int i = 0;
                while (i < cLBRoles.CheckedIndices.Count)
                {

                    List<SqlParameter> parameters = new List<SqlParameter>();
                    parameters.Add(accesoProceso.CrearParametro("@TipoDeUsuarioFK", idTipoDeUsuarioAAgregar));
                    parameters.Add(accesoProceso.CrearParametro("@RolID", cLBRoles.CheckedIndices[i] + 1));
                    SqlDataReader lectorLoop = accesoProceso.Leer("insertarTipoDeUsuario_Roles", parameters);
                    lectorLoop.Close();

                    Console.WriteLine(i);
                    i++;
                }
                Console.WriteLine(cLBRoles.CheckedIndices.Count);
                //transaction.Commit();
                MessageBox.Show("Tipo de usuario Cargado");
                //accesoProceso.CommitTransaccion();

                /*  }
               catch
               {
                   MessageBox.Show("Marca un rol");
                   //transaction.Rollback();

               }
               accesoProceso.Cerrar();*/

            }
            catch (Exception ex)
            {
                //accesoProceso.RollbackTransaccion();
                MessageBox.Show("Error:" + ex.Message);
            }
        }
       
        private bool pasarControl()
        {
            if (cLBRoles.CheckedItems.Count <= 0)
            {
                MessageBox.Show("Marque un rol.");
                return false;
            }
            if (descripcionLabel.Text == "")
            {
                MessageBox.Show("Escriba un nombre de Usuario");
                return false;
            }
            return true;
        }
        
    }
}
