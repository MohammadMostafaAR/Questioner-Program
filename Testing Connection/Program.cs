using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace Testing_Connection
{
    class Program
    {
        static void Main(string[] args)
        {
            string connectionString = "Server=.;Database=Movies and Series;User Id=MOHAMMAD-MOSTAF\\Mohammad Mostafa;";

            using(SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                using(SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = connection;
                    cmd.CommandText = "SELECT * From Files";

                    SqlDataReader dataReader = cmd.ExecuteReader();

                    while (dataReader.Read())
                    {
                        string yearCreated = dataReader["Year_Created"].ToString();

                        Console.WriteLine(yearCreated);
                    }
                    dataReader.Close();
                }
                connection.Close();
            }
            Console.ReadKey();
        }
    }
}
