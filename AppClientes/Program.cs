using Repositorio;

namespace AppClientes;

class Program
{
    static readonly ClienteRepositorio repositorio = new();
    static void Main(string[] args)
    {
        repositorio.LerDadosCliente();

        while(true)
        {
            Menu();
            
            Console.ReadKey();
        }
    }

    static void Menu()
    {
        Console.Clear(); // Limpa a tela do console

        Console.WriteLine("Cadastro de Clientes");
        Console.WriteLine("--------------------");
        Console.WriteLine("1 - Cadastrar Cliente");
        Console.WriteLine("2 - Exibir Clientes");
        Console.WriteLine("3 - Editar Cliente");
        Console.WriteLine("4 - Excluir Cliente");
        Console.WriteLine("5 - Sair");
        Console.WriteLine("--------------------");

        EscolherOpcao();
    }

    static void EscolherOpcao()
    {
        Console.Write("Escolha uma opção: ");
            var opcao = Console.ReadLine();

            switch (opcao)
            {
                case "1":
                    repositorio.CadastrarCliente();
                    Menu();
                    break;
                case "2":
                    repositorio.ExibirClientes();
                    Menu();
                    break;
                case "3":
                    repositorio.EditarCliente();
                    Menu();
                    break;
                case "4":
                    repositorio.ExcluirCliente();
                    Menu();
                    break;
                case "5":
                    repositorio.GravarDadosCliente();
                    Console.WriteLine("Saindo...");
                    Environment.Exit(0);
                    break;
                default:
                    Console.WriteLine("Opção inválida! ");
                    Console.Write("[ENTER] Para voltar ao Menu ");
                    Console.ReadKey();
                    break;
            }
    }
}
