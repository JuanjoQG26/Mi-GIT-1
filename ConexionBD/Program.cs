using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//IMPORTO SQL
using System.Data.SqlClient;
namespace ConexionBD
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("\tConxion BD");
            SqlConnection conectar = new SqlConnection("Data Source = JUANJO; Initial Catalog=Conexion; User ID=Juanjo;Password=juanjonacional.10");
            try
            {
                conectar.Open();
                Console.WriteLine("Se realizo la conexion...");
                SqlCommand comando = new SqlCommand("SELECT * FROM Estudiante", conectar);
                SqlDataReader tabla = comando.ExecuteReader();

                try
                {
                    Console.WriteLine("Codigo\tNombre\tEdad\tNota");
                    while (tabla.Read())
                    {
                        Console.WriteLine(tabla[0] + "\t" + tabla[1] + "\t" + tabla[2] + "\t" + tabla[3]);

                    }
                    tabla.Close();
                }
                catch (SqlException e)
                {
                    Console.WriteLine("Fallo la conexion. " + e.Message);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Mal conexion: " + ex.ToString());
            }
            Console.ReadKey();
        }
    }
}
