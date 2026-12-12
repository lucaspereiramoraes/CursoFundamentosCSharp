using System.Security.Cryptography.X509Certificates;

namespace Modulo10;

public class TrabalhandoComStrings()
{
    public void ConvertendoParaMinusculo()
    {
        Console.Write("Digite algo: "); // Solicita ao usuário que digite algo
        var linha = Console.ReadLine(); // Lê a entrada do usuário e armazena na variável linha
        Console.WriteLine(linha.ToLower()); // Método ToLower que converte string para minúsculo
    }

    public void ConvertendoParaMaiusculo()
    {
        Console.Write("Digite algo: "); // Solicita ao usuário que digite algo
        var linha = Console.ReadLine(); // Lê a entrada do usuário e armazena na variável linha
        Console.WriteLine(linha.ToUpper()); // Método ToUpper que converte string para maiúsculo
    }

    public void MetodoSubstring()
    {
        Console.Write("Digite algo: ");
        var linha = Console.ReadLine();
        Console.WriteLine(linha.Substring(0, 3)); // Método Substring que retorna uma parte da string, neste caso os 3 primeiros caracteres
        
    }

    public void MetodoRange()
    {
        string nomeArquivo = "2026_12_07_backup.bak";

        string ano = nomeArquivo[..4]; // Obtém os 4 primeiros caracteres
        Console.WriteLine(ano);

        string extensao = nomeArquivo[^3..]; // Obtém os 3 últimos caracteres
        Console.WriteLine(extensao);

        string backup = nomeArquivo[11..^4]; // Obtém os caracteres do índice 11 até 4 caracteres antes do final da string
        Console.WriteLine(backup);

        string semBak = nomeArquivo[..^4]; // Obtém todos os caracteres da string, exceto os 4 últimos
        Console.WriteLine(semBak);
    }

    public void MetodoContain()
    {
        string nomeArquivo = "2026_12_07_backup.bak";

        if(nomeArquivo.Contains("backup")) // Verifica se a string contém a palavra "backup"
        {
            Console.WriteLine("Palavra encontrada");
            Console.WriteLine(nomeArquivo.Contains("backup")); // bool retorna true ou false
        } else
        {
            Console.WriteLine("Palavra não encontrada");
        }
    }

    public void MetodoTrim()
    {
        string nomeTeste = "**LUCAS MORAES**";

        Console.WriteLine("* TOTAL: " + nomeTeste.Trim('*')); // Método Trim que remove os caracteres especificados do início e do final da string
        Console.WriteLine("* INICIO: " + nomeTeste.TrimStart('*')); // Método TrimStart que remove os caracteres especificados do início da string
        Console.WriteLine("* FINAL: " + nomeTeste.TrimEnd('*')); // Método TrimEnd que remove os caracteres especificados do final da string
    }

    public void MetodoStartWwithEndWith()
    {
        string teste = "Curso Csharp";
 
        Console.WriteLine("* INICIO: " + teste.StartsWith("Curso")); // Verifica se a string começa com a palavra "Curso" 
        Console.WriteLine("* FINAL: " + teste.EndsWith("Csharp")); // Verifica se a string termina com a palavra "Csharp"
        // Retorna true ou false
    }

    public void MetodoReplace()
    {
        string trocar = "Curso Csharp";

        Console.WriteLine(trocar.Replace("Csharp", "C#")); // Método replace para alterar a cadeia de caracteres desejada
    }

    public void MetodoLength()
    {
        Console.Write("Digite algo: ");
        string ler = Console.ReadLine();
        Console.WriteLine(ler + " tem " + ler.Length + " caracteres");

    }
}
