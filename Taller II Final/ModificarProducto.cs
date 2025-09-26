using iText.Commons.Datastructures;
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
    public partial class ModificarProducto : Form
    {
        int idAModificar = 1;
        private DataTable table;
        public ModificarProducto()
        {
            InitializeComponent();
        }

        private void ModificarProducto_Load(object sender, EventArgs e)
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

        private void dGVProductos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }
            modificarButton.Enabled = true;
            modificarButton.Visible = true;
            idAModificar = Convert.ToInt32( dGVProductos.Rows[e.RowIndex].Cells["ProductoID"].Value.ToString());
            nombreProductoTB.Text = dGVProductos.Rows[e.RowIndex].Cells["NombreProducto"].Value.ToString();
            descripcionTB.Text = dGVProductos.Rows[e.RowIndex].Cells["Descripcion"].Value.ToString();
            nUDPrecioCompra.Value= Convert.ToUInt32(dGVProductos.Rows[e.RowIndex].Cells["PrecioCompra"].Value);
            nUDPrecioVenta.Value = Convert.ToUInt32(dGVProductos.Rows[e.RowIndex].Cells["PrecioVenta"].Value);
            nUDStock.Value = Convert.ToUInt32(dGVProductos.Rows[e.RowIndex].Cells["Stock"].Value);
            Console.WriteLine(idAModificar);
        }
        

        public bool pasarControl()
        {
            if (nombreProductoTB.Text == "")
            {
                MessageBox.Show("Ingrese un nuevo Nombre para el Producto");
                return false;
            }

            if (descripcionTB.Text == "")
            {
                MessageBox.Show("Ingrese una nueva Descripción para el Producto");
                return false;
            }
            if (nUDPrecioCompra.Value <= 0) {
                MessageBox.Show("Ingrese un valor válido para el Precio De Compra");
                return false;
            }

            if (nUDPrecioVenta.Value <= 0)
            {
                MessageBox.Show("Ingrese un valor válido para el Precio De Venta");
                return false;
            }

            if (nUDPrecioVenta.Value <= nUDPrecioCompra.Value)
            {
                MessageBox.Show("El Precio de Venta debe ser mayor al Precio de Compra");
                return false;
            }
            if (nUDStock.Value < 0) {
                MessageBox.Show("El valor del stock debe ser 0 o más");
                return false; }

            return true;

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

        private void modificarButton_Click(object sender, EventArgs e)
        {
            if (pasarControl() == false)
            {
                return;
            }


            try
            {
                AccesoProceso accesoProceso = new AccesoProceso();
                accesoProceso.Abrir();
                List<SqlParameter> parametros = new List<SqlParameter>();

                SqlParameter parametro = accesoProceso.CrearParametro("@ProductoID", idAModificar);
                parametros.Add(parametro);
                parametro = accesoProceso.CrearParametro("@nombreProducto", nombreProductoTB.Text);
                

                parametros.Add(parametro);
                parametro = accesoProceso.CrearParametro("@descripcion", descripcionTB.Text);
                parametros.Add(parametro);
                parametro = accesoProceso.CrearParametro("@precioCompra", Convert.ToInt32( nUDPrecioCompra.Value));
                parametros.Add(parametro);
                parametro = accesoProceso.CrearParametro("@precioVenta", Convert.ToInt32(nUDPrecioVenta.Value));
                parametros.Add(parametro);
                parametro = accesoProceso.CrearParametro("@stock", Convert.ToInt32(nUDStock.Value));
                parametros.Add(parametro);
                accesoProceso.Leer("modificarProducto", parametros);

                MessageBox.Show("Producto Modificado");
                refresh();

            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
            
            
        }

        private void filtrarTB_TextChanged(object sender, EventArgs e)
        {
            DataView dv = table.DefaultView;
            dv.RowFilter = "NombreProducto LIKE '" + filtrarTB.Text + "%'";
            dGVProductos.DataSource = dv;
        }
    }
}
