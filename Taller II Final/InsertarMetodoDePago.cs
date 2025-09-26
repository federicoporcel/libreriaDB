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
    public partial class InsertarMetodoDePago : Form
    {
        public InsertarMetodoDePago()
        {
            InitializeComponent();
        }

        private void InsertarMetodoDePago_Load(object sender, EventArgs e)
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
                AccesoProceso acceso = new AccesoProceso();
                acceso.Abrir();
                SqlParameter parametro = acceso.CrearParametro("@descripcion", descripciónTB.Text);
                acceso.Leer("insertarMetodoDePago", parametro);
                MessageBox.Show("Método de Pago Cargado");
                acceso.Cerrar();

            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
        }

        private bool pasarControl()
        {
            if (descripciónTB.Text == "")
            {
                MessageBox.Show("Inserte un Método de Pago");
                return false;
            }

            if (descripciónTB.Text.Length >= 50)
            {
                MessageBox.Show("El método de pago debe ser más corto");
                return false;
            }
            return true;
        }

    }
}
