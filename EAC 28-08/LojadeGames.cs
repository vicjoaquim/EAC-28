using LojaDeGames.Models;

namespace LojaDeGames.Repository
{
    public class LojaService
    {
        private readonly JogoRepository _jogoRepo;
        private readonly ClienteRepository _clienteRepo;
        private readonly CompraRepository _compraRepo;

        public LojaService(JogoRepository jogoRepo, ClienteRepository clienteRepo, CompraRepository compraRepo)
        {
            _jogoRepo = jogoRepo;
            _clienteRepo = clienteRepo;
            _compraRepo = compraRepo;
        }

        public void RegistrarCompra(int clienteId, List<int> jogosIds)
        {
            var cliente = _clienteRepo.GetById(clienteId);
            if (cliente == null)
                throw new Exception("Cliente não encontrado!");

            var jogos = jogosIds
                .Select(id => _jogoRepo.GetById(id))
                .Where(j => j != null)
                .Cast<Jogo>()
                .ToList();

            if (jogos.Count == 0)
                throw new Exception("Nenhum jogo válido informado!");

            decimal total = jogos.Sum(j => j.Preco);

            var compra = new Compra
            {
                ClienteId = clienteId,
                Data = DateTime.Now,
                Total = total,
                JogosIds = jogos.Select(j => j.Id).ToList()
            };

            _compraRepo.Add(compra);
        }
    }
}
