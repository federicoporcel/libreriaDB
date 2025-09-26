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
    public partial class Menu : Form
    {
        public Usuario usuario { get; set; }

        public Menu() {
            InitializeComponent();
        }

        private void Menu_Load(object sender, EventArgs e) {
            Console.WriteLine(usuario.nomYApe);
            AccesoProceso accesoProceso = new AccesoProceso();
            accesoProceso.Abrir();
            //SqlTransaction transaction;
            //transaction=accesoProceso.conexion.BeginTransaction();
            try { 
            SqlParameter parametro = accesoProceso.CrearParametro("@tipoDeUsuario", usuario.tipodeUsuarioID);
            SqlDataReader lector = accesoProceso.Leer("SeleccionarDescripcion", parametro);
            string descripcion="";
            while (lector.Read())
            {
                descripcion = lector["Descripcion"].ToString();
            }

            accesoProceso.Cerrar();
            AccesoProceso accesoProceso2 = new AccesoProceso();
            accesoProceso2.Abrir();
            SqlParameter parametro2 = accesoProceso.CrearParametro("@tipoDeUsuario", usuario.tipodeUsuarioID);
            lector = accesoProceso2.Leer("SeleccionarRolesDeUsuario", parametro2);
            while (lector.Read())
            {
                if (Int32.Parse(lector["rolFK"].ToString()) == 1)
                {
                    gBGestionarUsuarios.Visible = true;
                    gBGestionarUsuarios.Enabled= true;
                }
                if (Int32.Parse(lector["rolFK"].ToString()) == 2)
                {
                    gBGestionarProductos.Visible = true;
                    gBGestionarProductos.Enabled = true;
                }
                if (Int32.Parse(lector["rolFK"].ToString()) == 3)
                {
                    gBGestionarVentas.Visible = true;
                    gBGestionarVentas.Enabled = true;
                }
            }
//            transaction.Commit();


            Console.WriteLine(usuario.nomYApe);
            tipoDeUsuarioLabel.Text = "Tipo De Usuario: "+descripcion;
                bienvenidoLabel.Text=bienvenidoLabel.Text+" "+ usuario.nomYApe;
            }
            catch
            {
  //              transaction.Rollback();
                MessageBox.Show("Error");

            }
        }

        private void agregarUsuarioButton_Click(object sender, EventArgs e) {
            AgregarUsuario agregarUsuario = new AgregarUsuario();

            agregarUsuario.Show();
        }

        private void agregarTipoUsuario_Click(object sender, EventArgs e) {
            AgregarTipoDeUsuario agregarPerfil = new AgregarTipoDeUsuario();
            agregarPerfil.Show();
        }

        private void efectuarVentaButton_Click(object sender, EventArgs e) {
            EfectuarVenta myEfectuarVenta = new EfectuarVenta();
            myEfectuarVenta.Show();
        }

        private void agregarProducto_Click(object sender, EventArgs e) {
            AgregarProducto agregarProducto = new AgregarProducto();
            agregarProducto.Show();
        }

        private void gestionarRecaudacionesButton_Click(object sender, EventArgs e)
        {

        }

        private void modificarUsuarioButton_Click(object sender, EventArgs e)
        {
            ModificarUsuario modificarUsuario=new ModificarUsuario();
            modificarUsuario.Show();
        }

        private void eliminarUsuarioButton_Click(object sender, EventArgs e)
        {
            EliminarUsuario eliminarUsuario = new EliminarUsuario();
            eliminarUsuario.Show();
        }

        private void gestionarVentas_Click(object sender, EventArgs e)
        {
            GestionarVentas gestionarVentas=new GestionarVentas();
            gestionarVentas.Show();
        }

        private void gerenteLabel_Click(object sender, EventArgs e)
        {

        }

        private void volverButton_Click(object sender, EventArgs e)
        {
            this.Hide();
            login.Instance.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            EliminarProducto eliminarProducto = new EliminarProducto();
            eliminarProducto.Show();

        }

        private void gBGestionarProductos_Enter(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            MostrarCatalogo mostrarCatalogo = new MostrarCatalogo();
            mostrarCatalogo.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            ModificarProducto modificarProducto = new ModificarProducto(); modificarProducto.Show();
        }

        private void AgregarMetodoButton_Click(object sender, EventArgs e)
        {
            InsertarMetodoDePago insertarMetodoDePago = new InsertarMetodoDePago();
            insertarMetodoDePago.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            RealizarBackupBaseDeDatos realizarBackupBaseDeDatos=new RealizarBackupBaseDeDatos();
            realizarBackupBaseDeDatos.Show();
        }

        private void tipoDeUsuarioLabel_Click(object sender, EventArgs e)
        {

        }
    }
}
