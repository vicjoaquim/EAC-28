using LojaDeGames.Models;
using LojaDeGames.Repository;

class Program
{
    static void Main()
    {
        string connStr = "Server=localhost;Database=LojaDeGames;User Id=sa;Password=MinhaSenha;TrustServerCertificate=True;";

        var jogoRepo = new JogoRepository(connStr);
        var clienteRepo = new ClienteRepository(connStr);
        var compraRepo = new CompraRepository(connStr);
        var service = new LojaService(jogoRepo, clienteRepo, compraRepo);

        while (true)
        {
            Console.WriteLine("\n=== LOJA DE GAMES (SQL) ===");
            Console.WriteLine("1 - Cadastrar Jogo");
            Console.WriteLine("2 - Listar Jogos");
            Console.WriteLine("3 - Cadastrar Cliente");
            Console.WriteLine("4 - Listar Clientes");
            Console.WriteLine("5 - Registrar Compra");
            Console.WriteLine("0 - Sair");
            Console.Write("Opção: ");
            var opcao = Console.ReadLine();

            try
            {
                switch (opcao)
                {
                    case "1":
                        Console.Write("Nome do jogo: ");
                        var nome = Console.ReadLine();
                        Console.Write("Preço: ");
                        var preco = decimal.Parse(Console.ReadLine() ?? "0");
                        jogoRepo.Add(new Jogo { Nome = nome, Preco = preco });
                        Console.WriteLine("Jogo cadastrado!");
                        break;

                    case "2":
                        foreach (var j in jogoRepo.GetAll())
                            Console.WriteLine($"{j.Id} - {j.Nome} - R$ {j.Preco}");
                        break;

                    case "3":
                        Console.Write("Nome do cliente: ");
                        var nomeC = Console.ReadLine();
                        Console.Write("Email: ");
                        var email = Console.ReadLine();
                        clienteRepo.Add(new Cliente { Nome = nomeC, Email = email });
                        Console.WriteLine("Cliente cadastrado!");
                        break;

                    case "4":
                        foreach (var c in clienteRepo.GetAll())
                            Console.WriteLine($"{c.Id} - {c.Nome} ({c.Email})");
                        break;

                    case "5":
                        Console.Write("ID do Cliente: ");
                        int idC = int.Parse(Console.ReadLine() ?? "0");
                        Console.Write("IDs dos jogos (separados por vírgula): ");
                        var ids = Console.ReadLine()?.Split(",").Select(int.Parse).ToList() ?? new List<int>();
                        service.RegistrarCompra(idC, ids);
                        Console.WriteLine("Compra registrada!");
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Opção inválida!");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro: {ex.Message}");
            }
        }
    }
}
