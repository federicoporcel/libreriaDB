using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Taller_II_Final
{
    public partial class EfectuarVenta : Form
    {
        List<(int id, string descripcion)> tuplas = new List<(int, string)>();
        DataTable dt=new DataTable();
        int precioTotal=0;
        List<Producto> productoLista = new List<Producto>();
        bool metodoPagoFlag=false;
        public EfectuarVenta() {
            InitializeComponent();
        }

        private void EfectuarVenta_Load(object sender, EventArgs e) {
            //dGVProductos.Rows[0].Cells[0].Value = "Exito!";
            precioTotal = 0;
            AccesoProceso accesoProceso = new AccesoProceso();
            accesoProceso.Abrir();
            SqlCommand command = accesoProceso.CrearComandoProcedimiento("mostrarProductosActivos");
            SqlDataAdapter sd = new SqlDataAdapter(command);
            DataTable dt = new DataTable();
            sd.Fill(dt);
            dGVProductos.DataSource= dt;
            accesoProceso.Cerrar();

            AccesoProceso accesoProcesoMetodosDePago=new AccesoProceso();
            accesoProcesoMetodosDePago.Abrir();
            SqlDataReader lector= accesoProcesoMetodosDePago.LeerProcedimiento("seleccionarMetodosDePago");
            (int metodoDePagoID, string metodoDePagoDescripcion) tuple = (0, "");
            while (lector.Read())
            {
                tuple.metodoDePagoID = Convert.ToInt32(lector["metodoDePagoID"]);
                tuple.metodoDePagoDescripcion = (lector["Descripcion"].ToString());
                tuplas.Add(tuple);
            }
            int i = 0;
            while (i < tuplas.Count)
            {
                cBMetodosDePago.Items.Add(tuplas[i].descripcion);
                i++;
            }
            lector.Close();

            accesoProceso.Abrir();
            lector = accesoProceso.LeerProcedimiento("mostrarProductosActivos");
            
            //while (lector.Read())
            //{
            //    Producto producto=new Producto(Convert.ToInt32(lector["ProductoID"]), Convert.ToInt32(lector["PrecioVenta"]));
            //    productoLista.Add(producto);
            //}
            //Console.WriteLine(productoLista[0].Id);
            lector.Close();
            dt.Columns.Add("Nombre Producto");
            dt.Columns.Add("Precio Venta");
            
            //dt.Columns.Add("Stock");
        }

        private void dGVProductos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.RowIndex < 0 || e.RowIndex >= dGVProductos.RowCount - 1)
            {
                return;
            }

            int idACargar = Convert.ToInt32( dGVProductos.Rows[e.RowIndex].Cells[0].Value.ToString());
            Producto productoUnico = yaCargado(idACargar);
            if (productoUnico != null)
            {
                if (controlStock(productoUnico) == false)
                {
                    return;
                }
                else
                {
                    productoUnico.SumarACantidad();
                }

            }
            else
            {
                //string nombre = (dGVProductos.Rows[e.RowIndex].Cells[1].Value.ToString());
                int precio = Convert.ToInt32(dGVProductos.Rows[e.RowIndex].Cells[4].Value.ToString());
                int stock = Convert.ToInt32(dGVProductos.Rows[e.RowIndex].Cells[5].Value.ToString());
                productoLista.Add(new Producto(idACargar,precio,stock));
            }

            dGVVenta.Rows.Add();
            int ultimaFila =dGVVenta.Rows.Count-1;
            

            dGVVenta.Rows[ultimaFila].Cells[0].Value= dGVProductos.Rows[e.RowIndex].Cells[0].Value;
            dGVVenta.Rows[ultimaFila].Cells[1].Value = dGVProductos.Rows[e.RowIndex].Cells[1].Value;
            dGVVenta.Rows[ultimaFila].Cells[2].Value = dGVProductos.Rows[e.RowIndex].Cells[4].Value;
            dGVVenta.Rows[ultimaFila].Cells[3].Value = dGVProductos.Rows[e.RowIndex].Cells[5].Value;

            precioTotal = precioTotal+ Convert.ToInt32(dGVVenta.Rows[ultimaFila].Cells[2].Value.ToString());
            sumaTotalLabel.Text = "$"+ precioTotal.ToString()+".00";
            //dGVVenta.Rows[e.RowIndex].Cells[1].Value = dGVProductos.Rows[e.RowIndex].Cells[1].Value;
            //dGVVenta.Rows[e.RowIndex].Cells[2].Value = dGVProductos.Rows[e.RowIndex].Cells[2].Value;
            //dGVVenta.Rows[e.RowIndex].Cells[3].Value = dGVProductos.Rows[e.RowIndex].Cells[3].Value;

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            //foreach(DataGridViewRow row in dGVVenta.Rows)
            //{
            //    int id= Convert.ToInt32( row.Cells[0].Value);
            //    Producto productoUnico = yaCargado(id);
            //    if (productoUnico!= null)
            //    {

            //    }
            //}
            if (PasarControl() == false)
            {
                return;
            }
            DateTime dateTime = DateTime.Now;
            AccesoProceso accesoProceso = new AccesoProceso();
            accesoProceso.Abrir();            
            List<SqlParameter> parametros= new List<SqlParameter>();
            try
            {
                parametros.Add(accesoProceso.CrearParametro("@totalVenta", precioTotal));
                parametros.Add(accesoProceso.CrearParametro("@fecha", dateTime.ToString()));
                parametros.Add(accesoProceso.CrearParametro("@nomYApeCliente", nomYApeTB.Text));
                parametros.Add(accesoProceso.CrearParametro("@metodoDePagoFK", cBMetodosDePago.SelectedIndex + 1));
                accesoProceso.Leer("insertarVenta", parametros);

            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            accesoProceso.Cerrar();


            accesoProceso.Abrir();
            int ultimoID = 1;
            try
            {
                SqlDataReader lector = accesoProceso.LeerProcedimiento("obtenerUltimaVenta");
                while (lector.Read())
                {
                    ultimoID = Convert.ToInt32(lector[0].ToString());
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
            accesoProceso.Cerrar();

            cargarDetalle(ultimoID);

            actualizarStock();

            MessageBox.Show("Venta Cargada");

            refresh();
            

        }

        private void dGVVenta_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }
            Console.WriteLine(e.RowIndex);
        }

        private void test_Click(object sender, EventArgs e)
        {
           Console.Write(dGVVenta.Rows.Add());
        }

        private void cancelButton_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Desea Cancelar la operación?", "Cancelar", MessageBoxButtons.YesNo);
            if (result == DialogResult.No)
            {
                return ;
            }

            refresh();
        }

        private Producto yaCargado(int id)
        {
            foreach (Producto producto in productoLista)
            {
                if (producto.Cargado(id))
                {
                    return producto;
                }
            }
            return null;
        }

        private void refresh()
        {
            precioTotal = 0;
            AccesoProceso accesoProceso = new AccesoProceso();
            accesoProceso.Abrir();
            SqlCommand command = accesoProceso.CrearComandoProcedimiento("mostrarProductosActivos");
            SqlDataAdapter sd = new SqlDataAdapter(command);
            DataTable dt = new DataTable();
            sd.Fill(dt);
            dGVProductos.DataSource = dt;
            accesoProceso.Cerrar();

            //AccesoProceso accesoProcesoMetodosDePago = new AccesoProceso();
            //accesoProcesoMetodosDePago.Abrir();
            //SqlDataReader lector = accesoProcesoMetodosDePago.LeerProcedimiento("seleccionarMetodosDePago");
            //(int metodoDePagoID, string metodoDePagoDescripcion) tuple = (0, "");
            //while (lector.Read())
            //{
            //    tuple.metodoDePagoID = Convert.ToInt32(lector["metodoDePagoID"]);
            //    tuple.metodoDePagoDescripcion = (lector["Descripcion"].ToString());
            //    tuplas.Add(tuple);
            //}
            //int i = 0;
            //while (i < tuplas.Count)
            //{
            //    cBMetodosDePago.Items.Add(tuplas[i].descripcion);
            //    i++;
            //}
            //lector.Close();

            accesoProceso.Abrir();
            SqlDataReader lector = accesoProceso.LeerProcedimiento("mostrarProductosActivos");
            productoLista = new List<Producto>();
            //while (lector.Read())
            //{
            //    Producto producto = new Producto(Convert.ToInt32(lector["ProductoID"]), Convert.ToInt32(lector["PrecioVenta"]));
            //    productoLista.Add(producto);
            //}
            //Console.WriteLine(productoLista[0].Id);
            lector.Close();
            dt.Columns.Add("Nombre Producto");
            dt.Columns.Add("Precio Venta");
            dGVVenta.Rows.Clear();
            sumaTotalLabel.Text=precioTotal.ToString();
            //dt.Columns.Add("Stock");
        }

        private bool controlStock(Producto producto)
        {
            if (producto.HayStock()==true)
            {
                //producto.SumarACantidad();
                return true;
            }
            else
            {
                MessageBox.Show("La cantidad de elementos que desea comprar excede el stock.");
                return false;
            }
        }

        private bool PasarControl()
        {
            if (metodoPagoFlag == false)
            {
                MessageBox.Show("Seleccione un Método de Pago");
                return false;
            }
            if (precioTotal <= 0) {
                MessageBox.Show("La venta debe ser de un valor mayor que $0");
                return false;
            }
            if (nomYApeTB.Text == "")
            {
                MessageBox.Show("Ingrese el nombre del cliente.");
                return false;
            }

            return true;
            
        }

        private void cBMetodosDePago_SelectedIndexChanged(object sender, EventArgs e)
        {
            Console.WriteLine(cBMetodosDePago.SelectedIndex);
            metodoPagoFlag = true;
        }

        public void cargarDetalle(int idVenta)
        {
            AccesoProceso accesoProceso= new AccesoProceso();
            
            List<SqlParameter> parameters = new List<SqlParameter>();
            

            try
            {
                foreach (DataGridViewRow row in dGVVenta.Rows)
                {
                    accesoProceso.Abrir();
                    parameters = new List<SqlParameter>();
                    SqlParameter parametroVenta = (accesoProceso.CrearParametro("@ventaFK", idVenta));
                    parameters.Add(parametroVenta);
                    parameters.Add(accesoProceso.CrearParametro("@productoFK", Convert.ToInt16(row.Cells[0].Value.ToString())));
                    accesoProceso.Leer("insertarDetalle", parameters);
                    accesoProceso.Cerrar();
                }
                
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }

            
                
        }

        private void testb_Click(object sender, EventArgs e)
        {
            AccesoProceso accesoProceso = new AccesoProceso();
            accesoProceso.Abrir();
            SqlDataReader lector = accesoProceso.LeerProcedimiento("obtenerUltimaVenta");
            while (lector.Read()) {
                Console.WriteLine(lector[0]);
                    }
        }

        private void actualizarStock()
        {
            try
            {
                AccesoProceso acceso = new AccesoProceso();
                foreach (Producto producto in productoLista)
                {
                    acceso.Abrir();
                    List<SqlParameter> parameters = new List<SqlParameter>();
                    SqlParameter parametroStockARestar = acceso.CrearParametro("@stockARestar", producto.cantidadACargar);
                    parameters.Add(parametroStockARestar);
                    SqlParameter parametroID = acceso.CrearParametro("idProducto", producto.Id);
                    parameters.Add(parametroID);
                    acceso.Leer("actualizarStock", parameters);
                    acceso.Cerrar();
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
            
        }
    }
}
