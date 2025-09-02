using LojaDeGames.Models;
using LojaDeGames.Repository;

namespace LojaDeGames.Services
{
    public class LojaService
    {
        private readonly ClienteRepository _clienteRepo;
        private readonly JogoRepository _jogoRepo;
        private readonly CompraRepository _compraRepo;

        public LojaService(string connStr)
        {
            _clienteRepo = new ClienteRepository(connStr);
            _jogoRepo = new JogoRepository(connStr);
            _compraRepo = new CompraRepository(connStr);
        }

        public void CadastrarCliente(Cliente c) => _clienteRepo.Add(c);
        public void CadastrarJogo(Jogo j) => _jogoRepo.Add(j);
        public void RegistrarCompra(Compra compra) => _compraRepo.Add(compra);
    }
}
    