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
    public partial class EliminarProducto : Form
    {
        int id = 0;
        DataTable table;
        public EliminarProducto()
        {
            InitializeComponent();
        }

        private void EliminarProducto_Load(object sender, EventArgs e)
        {
            AccesoProceso accesoProceso = new AccesoProceso();
            accesoProceso.Abrir();
            SqlCommand command = accesoProceso.CrearComandoProcedimiento("mostrarProductosActivos");
            SqlDataAdapter sd = new SqlDataAdapter(command);
            DataTable dt = new DataTable();
            sd.Fill(dt);
            dGVProductos.DataSource = dt;
            table = dt;
            accesoProceso.Cerrar();
        }

        private void eliminarButton_Click(object sender, EventArgs e)
        {
            AccesoProceso accesoProceso = new AccesoProceso();
            accesoProceso.Abrir();
            SqlParameter parametro = accesoProceso.CrearParametro("@productoID",id);
            SqlDataReader lector = accesoProceso.Leer("eliminarProducto", parametro);
            MessageBox.Show("El producto elegido ha sido eliminado con éxito.");
            accesoProceso.Cerrar();
            refresh();
        }

        private void dGVProductos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }
            id = Convert.ToInt32( dGVProductos.Rows[e.RowIndex].Cells[0].Value);
            idLabel.Text=id.ToString();
            nombreProductoLabel.Text= dGVProductos.Rows[e.RowIndex].Cells[1].Value.ToString();
            stockLabel.Text = dGVProductos.Rows[e.RowIndex].Cells[5].Value.ToString();
        }
        private void refresh()
        {
            AccesoProceso accesoProceso = new AccesoProceso();
            accesoProceso.Abrir();
            SqlCommand command = accesoProceso.CrearComandoProcedimiento("mostrarProductosActivos");
            SqlDataAdapter sd = new SqlDataAdapter(command);
            DataTable dt = new DataTable();
            sd.Fill(dt);
            dGVProductos.DataSource = dt;
            table = dt;
            accesoProceso.Cerrar();
        }

        private void filterTB_TextChanged(object sender, EventArgs e)
        {
            DataView dv = table.DefaultView;
            dv.RowFilter = "NombreProducto LIKE '" + filtrarTB.Text + "%'";
            dGVProductos.DataSource = dv;
        }

        private void volverButton_Click(object sender, EventArgs e)
        {
            
        }
    }
}
