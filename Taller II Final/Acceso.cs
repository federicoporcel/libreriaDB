using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Taller_II_Final
{
    public class Acceso
    {
        protected SqlTransaction transaction;
        public SqlConnection conexion { get; set; }
        
        public void Abrir()
        {
            //TODO: Cambiar ConnectionString en la notebook
            conexion = new SqlConnection();
            conexion.ConnectionString = "data source=DESKTOP-RC8EGGL\\SQLEXPRESS;initial catalog=libreriaDB;trusted_connection=true";
            conexion.Open();
        }

        public void Cerrar()
        {
            conexion.Close();
            conexion.Dispose();
            conexion = null;
            GC.Collect();
        }

        public virtual SqlCommand CrearComando(string sql)

        {
            SqlCommand comando = new SqlCommand();
            comando.CommandText = sql;
            comando.CommandType = CommandType.Text;
            comando.Connection = conexion;
            if (transaction != null)
            {
                comando.Transaction= transaction;
            }
            return comando;
        }
        public int Escribir(string sql)
        {
            SqlCommand comando = CrearComando(sql);
            int filas = 0;
            try
            {
                filas = comando.ExecuteNonQuery();

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                filas = -1;
            }
            return filas;
        }

        public SqlDataReader Leer(string sql)
        {
            SqlCommand comando = CrearComando(sql);
            string[] datos = new string[1];
            SqlDataReader lector = comando.ExecuteReader();
            return lector;

        }

        public int LeerEscalar(string sql)
        {
            SqlCommand comando = CrearComando(sql);
            int escalar = int.Parse(comando.ExecuteScalar().ToString());
            return escalar;
        }

        public void IniciarTransaccion()
        {
            transaction=conexion.BeginTransaction();
        }

        public void CommitTransaccion()
        {
            //transaction.Commit();
            transaction = null;
        }

        public void RollbackTransaccion()
        {
            transaction.Rollback();
            transaction = null;
        }

        public void backupBaseDeDatos(string localizacion)
        {
            try
            {
                
                
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }

            this.Abrir();
            
            string cmd = "BACKUP DATABASE libreriaDB TO DISK = '" + localizacion + "'";
            //+ " - " + DateTime.Now.ToString("dd-MM-yyyy--HH--mm--ss")
            SqlCommand sqlCommand = this.CrearComando(cmd);
            sqlCommand.ExecuteNonQuery();
            MessageBox.Show("Backup Realizado exitosamente");
            this.Cerrar();
        }

    }
}

