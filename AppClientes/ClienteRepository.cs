using Cadastro;

namespace Repositorio;

public class ClienteRepositorio()
{
    public void GravarDadosCliente() // Método para gravar os dados da lista de clientes no arquivo clientes.txt
    {
        var json = System.Text.Json.JsonSerializer.Serialize(clientes); // Serializa a lista de clientes para o formato JSON

        File.WriteAllText("clientes.txt", json); // Grava os dados serializados no arquivo clientes.txt
    }

    public void LerDadosCliente() // Método para ler os dados do arquivo clientes.txt e desserializar para a lista de clientes
    {
        if(File.Exists("clientes.txt")) // Verifica se o arquivo existe antes de tentar ler os dados
        {
        var dados = File.ReadAllText("clientes.txt"); // Lê os dados do arquivo clientes.txt
        var clientesArquivo = System.Text.Json.JsonSerializer.Deserialize<List<Cliente>>(dados); // Desserializa os dados do arquivo para uma lista de clientes

        clientes.AddRange(clientesArquivo); // Adiciona os clientes lidos do arquivo à lista de clientes
        }
    }

    public List<Cliente> clientes = new List<Cliente>();

    public void ImprimirCliente(Cliente cliente)
    {
        Console.WriteLine("ID................: " + cliente.Id);
        Console.WriteLine("Nome..............: " + cliente.Nome);
        Console.WriteLine("Desconto..........: " + cliente.Desconto);
        Console.WriteLine("Data de Nascimento: " + cliente.DataNascimento);
        Console.WriteLine("Data de Cadastro..: " + cliente.CadastradoEm);
        Console.WriteLine("---------------------------------------");
    }

    public void ExibirClientes()
    {
        Console.Clear();

        foreach(var cliente in clientes)
        {
            ImprimirCliente(cliente);
        }
        Console.Write("[ENTER] Para voltar ao Menu ");
        Console.ReadKey(); // Aguarda o usuário pressionar uma tecla antes de continuar
    }

    public Cliente EscolherCliente()
    {
        Console.Clear();

        Console.Write("Informe o código do cliente: ");
        var codigo = Console.ReadLine();

        if (!int.TryParse(codigo, out var id))
        {
            Console.WriteLine("Código inválido!");
            Console.Write("[ENTER] Para voltar ao Menu ");
            Console.ReadKey();
            return null;
        }

        var cliente = clientes.FirstOrDefault(p => p.Id == id);

        if(cliente == null)
        {
            Console.WriteLine("Cliente não encontrado! ");
            Console.Write("[ENTER] Para voltar ao Menu ");
            Console.ReadKey();
        }
        return cliente;
    }

    public (string nome, DateOnly dataDeNascimento, decimal desconto) DadosDeCadastroCliente() // Passando os parametros para retornar
    {
        Console.Write("Nome: ");
        var nome = Console.ReadLine();
        Console.Write(Environment.NewLine); // Adiciona uma linha em branco para separar a entrada do usuário da próxima linha de saída

        Console.Write("Data de nascimento: ");
        var dataDeNascimento = DateOnly.Parse(Console.ReadLine()); // DateOnly.Parse Converte a entrada do usuário para o tipo DateOnly
        Console.Write(Environment.NewLine);

        Console.Write("Desconto: ");
        var desconto = decimal.Parse(Console.ReadLine()); // decimal.Parse Converte a entrada do usuário para o tipo decimal
        Console.Write(Environment.NewLine);

        

        return (nome, dataDeNascimento, desconto); // Retornando as variaveis desejadas
    }

    public void CadastrarCliente()
    {
        Console.Clear();

        var dados = DadosDeCadastroCliente();

        var cliente = new Cliente(); // Instanciando Cliente para atribuir os valores das variáveis criadas no método CadastrarCliente

        cliente.Id = clientes.Count + 1;
        cliente.Nome = dados.nome;
        cliente.DataNascimento = dados.dataDeNascimento;
        cliente.Desconto = dados.desconto;
        cliente.CadastradoEm = DateTime.Now;

        clientes.Add(cliente);

        Console.WriteLine("Cliente cadastrado com sucesso!");
        ImprimirCliente(cliente);
        Console.Write("[ENTER] Para voltar ao Menu ");
        Console.ReadKey(); // Aguarda o usuário pressionar uma tecla antes de continuar
    }

    public void EditarCliente()
    {
        var cliente = EscolherCliente();

        if (cliente == null)
            return;

        ImprimirCliente(cliente);

        var dados = DadosDeCadastroCliente();

        cliente.Nome = dados.nome;
        cliente.DataNascimento = dados.dataDeNascimento;
        cliente.Desconto = dados.desconto;
        cliente.CadastradoEm = DateTime.Now;

        Console.WriteLine("Cliente alterado com sucesso! ");
        ImprimirCliente(cliente);
        Console.Write("[ENTER] Para voltar ao Menu ");
        Console.ReadKey();
    }

    public void ExcluirCliente()
    {
        var cliente = EscolherCliente();

        if (cliente == null)
            return;

        ImprimirCliente(cliente);

        Console.WriteLine("Cliente removido com sucesso! ");

        clientes.Remove(cliente);
        
        Console.Write("[ENTER] Para voltar ao Menu ");

        Console.ReadKey();
    }
}