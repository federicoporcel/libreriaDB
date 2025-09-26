using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Taller_II_Final
{
    public partial class MostrarCatalogo : Form
    {
        public static MostrarCatalogo instance;
        int idImagen;
        DataTable table;
        public MostrarCatalogo()
        {
            InitializeComponent();
            instance = this;
        }

        private void MostrarCatalogo_Load(object sender, EventArgs e)
        {
            refresh();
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

        private void dGVProductos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0 || e.RowIndex >= dGVProductos.RowCount - 1)
                {
                    return;
                }
                idImagen = Convert.ToInt32(dGVProductos.Rows[e.RowIndex].Cells[8].Value);
                Console.WriteLine(idImagen);
                obtenerImagen(idImagen);
                tituloDataLabel.Text = dGVProductos.Rows[e.RowIndex].Cells["NombreProducto"].Value.ToString();

                DescripcionRTB.Text = dGVProductos.Rows[e.RowIndex].Cells[3].Value.ToString();
            }
            catch (Exception)
            {

                MessageBox.Show("Error");
            }
          
            



        }

        private void button1_Click(object sender, EventArgs e)
        {
            AccesoProceso accesoProceso = new AccesoProceso();
            accesoProceso.Abrir();
            SqlParameter parametro= accesoProceso.CrearParametro("@idImagen", 2);
            //SqlCommand command = accesoProceso.CrearComandoProcedimiento("obtenerImagen");
            SqlDataReader lector = accesoProceso.Leer("obtenerImagen", parametro);
            byte[] img=null; 
                while (lector.Read()) {
                img = (byte[])(lector[2]);
                    
                }
            pBProducto.Image = GetImage(img);

        }

        private Image GetImage(byte[] img)
        {
            using (MemoryStream stream = new MemoryStream(img))
            {
                Image image = Image.FromStream(stream);
                return image;
            }
        }

        private void obtenerImagen(int idImagen)
        {
            AccesoProceso accesoProceso = new AccesoProceso();
            accesoProceso.Abrir();
            SqlParameter parametro = accesoProceso.CrearParametro("@idImagen", idImagen);
            //SqlCommand command = accesoProceso.CrearComandoProcedimiento("obtenerImagen");
            SqlDataReader lector = accesoProceso.Leer("obtenerImagen", parametro);
            byte[] img = null;
            while (lector.Read())
            {
                img = (byte[])(lector[2]);

            }
            pBProducto.Image = GetImage(img);
        }

        private void filtrarTB_TextChanged(object sender, EventArgs e)
        {
            DataView dv = table.DefaultView;
            dv.RowFilter = "NombreProducto LIKE '" + filtrarTB.Text + "%'";
            dGVProductos.DataSource = dv;
        }
    }
}
