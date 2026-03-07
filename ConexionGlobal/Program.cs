using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ConexionGlobal
{
    internal static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            string nombreBD = "Colegio";

            if (!Existe(nombreBD))
            {


                try
                {
                    //string ruta = "Colegio.sql";
                    string argumentos = $"-S JUANJO -U Juanjo -P juanjonacional.10 -i Colegio.sql";

                    ProcessStartInfo consola = new ProcessStartInfo("sqlcmd", argumentos);
                    consola.UseShellExecute = false;
                    consola.RedirectStandardOutput = true;
                    consola.CreateNoWindow = true;

                    using (Process proceso = new Process())
                    {
                        proceso.StartInfo = consola;
                        proceso.Start();
                        string salida = proceso.StandardOutput.ReadToEnd();
                        proceso.WaitForExit();

                        MessageBox.Show("Scrip ejecutado correctamennte\n" + salida);
                    }
                }
                catch (Exception e)
                {
                    MessageBox.Show("Error al ejecutar el scrip " + e.Message);
                }
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Login());
        }

        public static bool Existe(string nombreBD)
        {
            string cadena = "Data Source=JUANJO;Initial Catalog=master;User ID=Juanjo;Password=juanjonacional.10";
            using (SqlConnection conexion = new SqlConnection(cadena))
            {
                try
                {
                    conexion.Open();
                    string sql = "SELECT COUNT(*) FROM sys.databases WHERE name = @nombre";
                    SqlCommand comando = new SqlCommand(sql, conexion);
                    comando.Parameters.AddWithValue("@nombre", nombreBD);
                    int count = (int)comando.ExecuteScalar();
                    return count > 0;
                }
                catch (Exception e)
                {
                    MessageBox.Show("Erro al verificar la BD " + e.Message);
                    return false;
                }
            }
        }
    }
}
