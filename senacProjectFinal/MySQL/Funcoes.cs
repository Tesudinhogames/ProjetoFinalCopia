using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using Mysqlx.Crud;

namespace senacProjectFinal
{
    internal class Funcoes
    {

        static string conexao = "";

        public static void Inserir(string insert)
        {
            using(MySqlConnection conectar = new MySqlConnection(conexao))
            {
                conectar.Open();

                using(MySqlCommand cmd = conectar.CreateCommand())
                {
                    cmd.CommandText = insert;
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static DataTable Pesquisar(string query)
        {
            using(MySqlConnection conectar = new MySqlConnection(conexao))
            {
                conectar.Open();
                using (MySqlCommand cmd = conectar.CreateCommand())
                {
                    cmd.CommandText = query;
                    DataTable dt = new DataTable();

                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);

                        return dt;
                    }
                }
            }
        }
    }
}
