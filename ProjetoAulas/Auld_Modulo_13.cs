namespace Modulo13;

public class TrabalhandoComArquivos
{
    public void AulaCriandoArquivo()
    {
        var escrever = new StreamWriter("Cadastro.txt", true); // true = acrescenta no arquivo, false = sobrescreve o arquivo
        Console.Write("Informe um nome: ");
        var nome = Console.ReadLine();

        escrever.WriteLine("Id...: " + Random.Shared.Next(1, 100)); // Gera um número aleatório entre 1 e 100
        escrever.WriteLine("Nome: " + nome);
        escrever.WriteLine("---------------------");
        escrever.Close(); // Fecha o arquivo, caso não feche, o arquivo ficará bloqueado e não poderá ser acessado por outro programa
    }

    public void AulaLendoArquivo()
    {
        /*var conteudo = File.ReadAllText("Cadastro.txt"); // Lê todo o conteúdo do arquivo e armazena em uma variável

        Console.WriteLine(conteudo);*/

        // ou

        var ler = new StreamReader("Cadastro.txt"); // Lê o arquivo linha por linha
        while(!ler.EndOfStream) // Enquanto não chegar no final do arquivo
        {
            var linha = ler.ReadLine();
            Console.WriteLine(linha);
        }
        ler.Close();
    }

    public void AulaExcluindoArquivo()
    {
        if(File.Exists("Cadastro.txt"));
        {
            File.Delete("Cadastro.txt");
        }
    }
}
