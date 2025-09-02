using MySql.Data.MySqlClient;
using System;
using System.Security.Cryptography;
using System.Text;
using static Mysqlx.Expect.Open.Types.Condition.Types;

namespace senacProjectFinal.MySQL
{
    public static class DatabaseHelper
    {
        private const string ConnectionString = "Server=127.0.0.1;port=3306;Uid=root;Database=senacProjectFinal;Password=The@2002;";




        public static bool VerificarCredenciais(string usuario, string senha)
        {
            using (var connection = new MySqlConnection(ConnectionString))
            {
                connection.Open();

                const string query = "SELECT 1 FROM Usuarios WHERE Usuario = @usuario AND Senha = @senha";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@usuario", usuario);
                    command.Parameters.AddWithValue("@senha", HashSenha(senha));

                    return command.ExecuteScalar() != null;
                }
            }
        }

        public static bool RegistrarUsuario(string usuario, string senha)
        {
            using (var connection = new MySqlConnection(ConnectionString))
            {
                connection.Open();

                const string query = "INSERT INTO Usuarios (Usuario, Senha) VALUES (@usuario, @senha)";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@usuario", usuario);
                    command.Parameters.AddWithValue("@senha", HashSenha(senha));

                    try
                    {
                        return command.ExecuteNonQuery() > 0;
                    }
                    catch (MySqlException ex)
                    {
                        if (ex.Number == 1062) // Duplicate entry
                            return false;

                        throw;
                    }
                }
            }
        }


                     //MySQL comando para criar o banco de dados e a tabela:

                   //CREATE DATABASE SistemaLogin;
                  //USE SistemaLogin;

                //CREATE TABLE Usuarios(
               //Id INT AUTO_INCREMENT PRIMARY KEY,
              // Usuario VARCHAR(50) NOT NULL UNIQUE,
             //Senha VARCHAR(255) NOT NULL
            //);


        private static string HashSenha(string senha)
        {
            using (var sha = SHA256.Create())
            {
                var bytes = Encoding.UTF8.GetBytes(senha);
                var hash = sha.ComputeHash(bytes);
                return Convert.ToBase64String(hash);
            }
        }
    }
}