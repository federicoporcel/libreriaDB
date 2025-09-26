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
using System.Net;

namespace Taller_II_Final
{
    public partial class AgregarProducto : Form
    {
        public AgregarProducto() {
            InitializeComponent();
        }

        private void imagenButton_Click(object sender, EventArgs e) {
            if (openFileDialogImagen.ShowDialog() == DialogResult.OK)
            {
                localizacionLabel.Text = openFileDialogImagen.FileName;
                //pbProducto.Image = openFileDialogImagen.FileName;
            }
        }

        private void domainUpDown1_SelectedItemChanged(object sender, EventArgs e) {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void insertarButton_Click(object sender, EventArgs e)
        {
            if (pasarControl() == false)
            {
                return;
            }
            try
            {
                cargarImagen();
                AccesoProceso accesoProceso = new AccesoProceso();
                accesoProceso.Abrir();
                SqlParameter[] parametros = new SqlParameter[6];
                SqlParameter parametro = accesoProceso.CrearParametro("@nombreProducto", this.nombreTB.Text);
                parametros[0] = parametro;
                parametro = accesoProceso.CrearParametro("@descripcion", this.descripcionTB.Text);
                parametros[1] = parametro;
                parametro = accesoProceso.CrearParametro("@PrecioCompra", Convert.ToInt32(this.precioCompraNUD.Value));
                parametros[2] = parametro;
                parametro = accesoProceso.CrearParametro("@PrecioVenta", Convert.ToInt32(this.precioVentaNUD.Value));
                parametros[3] = parametro;
                parametro = accesoProceso.CrearParametro("@Stock", Convert.ToInt32(this.stockNUD.Value));
                parametros[4] = parametro;
                parametro = accesoProceso.CrearParametro("@ImagenFK", idImagen());
                parametros[5] = parametro;
                SqlDataReader lector = accesoProceso.Leer("InsertarProducto", parametros);
                MessageBox.Show("DatosInsertados");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: ", ex.Message);
            }
            }
        private bool pasarControl()
        {
            if (nombreTB.Text.Length <= 0)
            {
                MessageBox.Show("Ingrese Nombre de Producto");
                return false;
              }
            if (descripcionTB.Text.Length <= 0)
            {
                MessageBox.Show("Ingrese Descripción de Producto");
                return false;
            }
            if (precioCompraNUD.Value<= 0)
            {
                MessageBox.Show("Ingrese Precio de Compra Válido");
                return false;
            }
            if (precioVentaNUD.Value <= 0)
            {
                MessageBox.Show("Ingrese Precio de Venta Válido.");
                return false;
            }
            if (precioVentaNUD.Value <= precioCompraNUD.Value)
            {
                MessageBox.Show("Ingrese Precio de Venta mayor que Precio de Compra.");
                return false;
            }
            if (stockNUD.Value<0) {
                MessageBox.Show("Inserte Nro. de Stock Mayor o Igual a 0");
                return false;
            }
            if(localizacionLabel.Text.Length <= 1)
            {
                MessageBox.Show("Seleccione una Imágen de Producto.");
                return false;
            }
            //if (nombreImagenTB.Text.Length <= 0)
            //{
            //    MessageBox.Show("Seleccione un nombre de Imágen.");
            //    return false;
            //}
            return true;
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void AgregarProducto_Load(object sender, EventArgs e)
        {
            Console.WriteLine(idImagen());
        }

        private void testButton_Click(object sender, EventArgs e)
        {
            cargarImagen();
        }
        // catch {
        //   MessageBox.Show("Gil de mierda");

        //}

        private void cargarImagen()
        {
            Acceso acceso = new Acceso();
            acceso.Abrir();

            //string imagenNombre=nombreImagenTB.Text;
            string ruta=localizacionLabel.Text;
            string comando = "INSERT INTO imagenes (imagen) values (( select * from openrowset (Bulk '"+ruta+"',single_blob)as T))";

            try
            {
                SqlDataReader lector = acceso.Leer(comando);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            acceso.Cerrar();
        }

        private int idImagen()
        {
            AccesoProceso accesoProceso = new AccesoProceso();
            accesoProceso.Abrir();
            SqlDataReader lector = accesoProceso.LeerProcedimiento("obtenerUltimaImagen");
            int test = 0;
            lector.Read();
            return Convert.ToInt32(lector["IDMasReciente"].ToString());
        }

    }
    }
//}
