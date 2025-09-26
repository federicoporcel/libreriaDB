using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Taller_II_Final
{
    public partial class GestionarVentas : Form
    {
        public static GestionarVentas instance;
        public int idSeleccionado=0;
        public string totalSeleccionado="";
        public string clienteSeleccionado = "";
        public string fechaSeleccionada = "";
        public int metodoDePagoSeleccionado = 0;
        DataTable table;
        public GestionarVentas()
        {
            
            InitializeComponent();
            instance = this;
        }

        private void GestionarVentas_Load(object sender, EventArgs e)
        {
            AccesoProceso accesoProceso = new AccesoProceso();
            accesoProceso.Abrir();
            SqlCommand command = accesoProceso.CrearComandoProcedimiento("seleccionarVentas");
            SqlDataAdapter sd = new SqlDataAdapter(command);
            DataTable dt = new DataTable();
            sd.Fill(dt);
            dGVVentas.DataSource = dt;
            table = dt;
            accesoProceso.Cerrar();
            //dGVVentas.Columns[0].HeaderCell.Style.Alignment=DataGridViewContentAlignment.MiddleRight;
            
            
        }

        private void dGVVentas_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex>= dGVVentas.RowCount-1)
            {
                return;
            }
            idSeleccionado = Convert.ToInt32(dGVVentas.Rows[e.RowIndex].Cells["ventaID"].Value.ToString());
            totalSeleccionado= (dGVVentas.Rows[e.RowIndex].Cells["totalVenta"].Value.ToString());
            clienteSeleccionado= (dGVVentas.Rows[e.RowIndex].Cells["nomYApeCliente"].Value.ToString());
            fechaSeleccionada = (dGVVentas.Rows[e.RowIndex].Cells["fecha"].Value.ToString());
            totalSeleccionado = (dGVVentas.Rows[e.RowIndex].Cells["totalVenta"].Value.ToString());
            metodoDePagoSeleccionado = Convert.ToInt32(dGVVentas.Rows[e.RowIndex].Cells["metodoDePagoFK"].Value);
            //Console.WriteLine(idSeleccionado+2);
            MostrarDetalle mostrarDetalle = new MostrarDetalle();
            mostrarDetalle.Show();
            
        }

        private void filterTB_TextChanged(object sender, EventArgs e)
        {
            DataView dv = table.DefaultView;
            dv.RowFilter = "nomYApeCliente LIKE '"+ filterTB.Text+"%'";
            dGVVentas.DataSource = dv;

        }
    }
}
