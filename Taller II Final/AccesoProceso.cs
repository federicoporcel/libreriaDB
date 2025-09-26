using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace Taller_II_Final
{
    public class AccesoProceso: Acceso
    {
        


        public SqlCommand CrearComando(string sql, SqlParameter parameter=null)
        {
            SqlCommand comando = new SqlCommand();
            comando.CommandText = sql;
            comando.CommandType = CommandType.StoredProcedure;
            comando.Connection = conexion;
            if (parameter != null)
            {
                comando.Parameters.Add(parameter);
            }
            return comando;
        }

        public SqlCommand CrearComandoProcedimiento(string sql)
        {
            SqlCommand comando = new SqlCommand();
            comando.CommandText = sql;
            comando.CommandType = CommandType.StoredProcedure;
            comando.Connection = conexion;
            return comando;
        }



        public SqlCommand CrearComando(string sql, SqlParameter[] parameters = null)
        {
            SqlCommand comando = new SqlCommand();
            comando.CommandText = sql;
            comando.CommandType = CommandType.StoredProcedure;
            comando.Connection = conexion;
            if (parameters != null)
            {
                for (int i = 0; i < parameters.Length; i++) {
                    comando.Parameters.Add(parameters[i]);
                }
            }
            return comando;
        }

        public SqlCommand CrearComando(string sql, List<SqlParameter> parameters = null)
        {
            SqlCommand comando = new SqlCommand();
            comando.CommandText = sql;
            comando.CommandType = CommandType.StoredProcedure;
            comando.Connection = conexion;
            if (parameters != null)
            {
                for (int i = 0; i < parameters.Count; i++)
                {
                    comando.Parameters.Add(parameters[i]);
                }
            }
            return comando;
        }

        public SqlParameter CrearParametro(string nombre, int valor)
        {
            SqlParameter parametro = new SqlParameter();
            parametro.ParameterName = nombre;
            parametro.Value = valor;
            parametro.DbType = DbType.Int32;
            return parametro;
        }
        public SqlParameter CrearParametro(string nombre, string valor)
        {
            SqlParameter parametro = new SqlParameter();
            parametro.ParameterName = nombre;
            parametro.Value = valor;
            parametro.DbType = DbType.String;
            return parametro;
        }

        public SqlDataReader Leer(string sql, SqlParameter parametro)
        {
            SqlCommand cmd = CrearComando(sql, parametro);
            return cmd.ExecuteReader();
        }

        public SqlDataReader Leer(string sql, SqlParameter[] parametros)
        {
            SqlCommand cmd = CrearComando(sql, parametros);
            return cmd.ExecuteReader();
        }

        public SqlDataReader Leer(string sql, List<SqlParameter> parametros)
        {
            SqlCommand cmd = CrearComando(sql, parametros);
            return cmd.ExecuteReader();
        }

        public SqlDataReader LeerProcedimiento(string sql)
        {
            SqlCommand cmd = CrearComandoProcedimiento(sql);
            return cmd.ExecuteReader();
        }

        

    }
}