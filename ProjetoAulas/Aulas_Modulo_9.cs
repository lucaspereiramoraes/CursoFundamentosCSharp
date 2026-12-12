namespace Conversores;

public class Conversor
{
    // Criando método para converter e fazer parse de valores
    public void ConvertAndParse()
    {
        int valor = int.Parse("1"); // Fazendo parse de string para int
        Console.WriteLine(valor);

        int numero = Convert.ToInt32("2"); // Fazendo conversão de string para int usando o método Convert.ToInt32
        Console.WriteLine(numero);

        bool booleano = bool.Parse("true"); // Fazendo parse de string para bool
        Console.WriteLine(booleano);
    }

    public void AulaTryParse()
    {
        var numero = "123456";

        if (int.TryParse(numero, out int numeroConvertido))
        {
            Console.WriteLine("O número foi convertido com sucesso");
        }
        Console.WriteLine(numeroConvertido);
    }
}