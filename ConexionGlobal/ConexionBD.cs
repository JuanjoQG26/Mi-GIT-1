using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Collections.Specialized;

namespace ConexionGlobal
{
    public static class ConexionBD
    {
        private static SqlConnection conectar;

        static ConexionBD()
        {
            conectar = new SqlConnection("Data Source = JUANJO; Initial Catalog=Colegio; User ID = Juanjo;Password=juanjonacional.10");
        }
        public static void AbrirConexion()
        {
            try
            {

                /*if (conectar == null)
                {
                    conectar = new SqlConnection("Data Source=JUANJO;Initial Catalog=Colegio;User ID=Juanjo;Password=juanjonacional.10");
                }*/
                if (conectar.State == System.Data.ConnectionState.Closed)
                {
                    conectar.Open();
                    MessageBox.Show("Se realizo la conexion...");
                }
                else
                {
                    MessageBox.Show("La conexión ya está abierta.");
                }

            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error al conectar " + ex.Message);
            }
        }

        public static void CerrarConexion()
        {
            try
            {
                if (conectar.State == System.Data.ConnectionState.Open)
                {
                    conectar.Close();
                    MessageBox.Show("Se cerro la conexion correctamente...");
                }
            }
            catch (SqlException e)
            {
                MessageBox.Show("Error al cerrar la conexion " + e.Message);
            }
        }

        //METODO para obtener el objeto de conexion activo (si se necesita en otro lugar)
        public static SqlConnection ObtenerConexion()
        {
            return conectar;
        }

        //Metodo para SELECT devuelve tabla
        public static SqlDataReader Consulta(string sql)
        {
            try
            {
                SqlCommand comando = new SqlCommand(sql, conectar);
                SqlDataReader tabla = comando.ExecuteReader();
                return tabla;
            }
            catch (SqlException e)
            {
                MessageBox.Show("Fallo la consulta " + e.Message);
                return null;
            }
        }

        //Metodo para insert, update, delete devuelve filas
        public static int Operar(string sql)
        {
            int num = -1;
            try
            {
                SqlCommand comando = new SqlCommand(sql, conectar);
                num = comando.ExecuteNonQuery();
                return num;
            }
            catch (SqlException e)
            {
                MessageBox.Show("Fallo en la operacion " + e.Message);
                return num;
            }
        }

        

    }
}
