using LojaDeGames.Models;
using Microsoft.Data.SqlClient;

namespace LojaDeGames.Repository
{
    public class ClienteRepository
    {
        private readonly string _connStr;

        public ClienteRepository(string connStr)
        {
            _connStr = connStr;
        }

        public void Add(Cliente cliente)
        {
            using var conn = new SqlConnection(_connStr);
            conn.Open();

            string sql = "INSERT INTO Cliente (Nome, Email) VALUES (@Nome, @Email)";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Nome", cliente.Nome);
            cmd.Parameters.AddWithValue("@Email", cliente.Email);
            cmd.ExecuteNonQuery();
        }

        public List<Cliente> GetAll()
        {
            var lista = new List<Cliente>();
            using var conn = new SqlConnection(_connStr);
            conn.Open();

            string sql = "SELECT Id, Nome, Email FROM Cliente";
            using var cmd = new SqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new Cliente
                {
                    Id = reader.GetInt32(0),
                    Nome = reader.GetString(1),
                    Email = reader.GetString(2)
                });
            }
            return lista;
        }

        public Cliente? GetById(int id)
        {
            using var conn = new SqlConnection(_connStr);
            conn.Open();

            string sql = "SELECT Id, Nome, Email FROM Cliente WHERE Id=@Id";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Id", id);

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new Cliente
                {
                    Id = reader.GetInt32(0),
                    Nome = reader.GetString(1),
                    Email = reader.GetString(2)
                };
            }
            return null;
        }
    }
}
