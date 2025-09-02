using LojaDeGames.Models;
using Microsoft.Data.SqlClient;

namespace LojaDeGames.Repository
{
    public class JogoRepository
    {
        private readonly string _connStr;

        public JogoRepository(string connStr)
        {
            _connStr = connStr;
        }

        public void Add(Jogo jogo)
        {
            using var conn = new SqlConnection(_connStr);
            conn.Open();

            string sql = "INSERT INTO Jogo (Nome, Preco) VALUES (@Nome, @Preco)";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Nome", jogo.Nome);
            cmd.Parameters.AddWithValue("@Preco", jogo.Preco);
            cmd.ExecuteNonQuery();
        }

        public List<Jogo> GetAll()
        {
            var lista = new List<Jogo>();
            using var conn = new SqlConnection(_connStr);
            conn.Open();

            string sql = "SELECT Id, Nome, Preco FROM Jogo";
            using var cmd = new SqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new Jogo
                {
                    Id = reader.GetInt32(0),
                    Nome = reader.GetString(1),
                    Preco = reader.GetDecimal(2)
                });
            }
            return lista;
        }

        public Jogo? GetById(int id)
        {
            using var conn = new SqlConnection(_connStr);
            conn.Open();

            string sql = "SELECT Id, Nome, Preco FROM Jogo WHERE Id=@Id";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Id", id);

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new Jogo
                {
                    Id = reader.GetInt32(0),
                    Nome = reader.GetString(1),
                    Preco = reader.GetDecimal(2)
                };
            }
            return null;
        }
    }
}
