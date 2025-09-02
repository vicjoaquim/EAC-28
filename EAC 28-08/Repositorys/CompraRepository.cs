using LojaDeGames.Models;
using Microsoft.Data.SqlClient;

namespace LojaDeGames.Repository
{
    public class CompraRepository
    {
        private readonly string _connStr;

        public CompraRepository(string connStr)
        {
            _connStr = connStr;
        }

        public void Add(Compra compra)
        {
            using var conn = new SqlConnection(_connStr);
            conn.Open();

            string sqlCompra = "INSERT INTO Compra (ClienteId, Data, Total) OUTPUT INSERTED.Id VALUES (@ClienteId, @Data, @Total)";
            using var cmd = new SqlCommand(sqlCompra, conn);
            cmd.Parameters.AddWithValue("@ClienteId", compra.ClienteId);
            cmd.Parameters.AddWithValue("@Data", compra.Data);
            cmd.Parameters.AddWithValue("@Total", compra.Total);

            int compraId = (int)cmd.ExecuteScalar();

            foreach (var jogoId in compra.JogosIds)
            {
                string sqlItem = "INSERT INTO CompraJogo (CompraId, JogoId) VALUES (@CompraId, @JogoId)";
                using var cmdItem = new SqlCommand(sqlItem, conn);
                cmdItem.Parameters.AddWithValue("@CompraId", compraId);
                cmdItem.Parameters.AddWithValue("@JogoId", jogoId);
                cmdItem.ExecuteNonQuery();
            }
        }

        public List<Compra> GetAll()
        {
            var lista = new List<Compra>();
            using var conn = new SqlConnection(_connStr);
            conn.Open();

            string sql = "SELECT Id, ClienteId, Data, Total FROM Compra";
            using var cmd = new SqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new Compra
                {
                    Id = reader.GetInt32(0),
                    ClienteId = reader.GetInt32(1),
                    Data = reader.GetDateTime(2),
                    Total = reader.GetDecimal(3)
                });
            }
            return lista;
        }
    }
}
