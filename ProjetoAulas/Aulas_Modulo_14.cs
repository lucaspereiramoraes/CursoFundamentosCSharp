namespace Modulo14;

public class TrabalhandoComLINQ()
{
    public void AulaWhere()
    {
        string nomeCompleto = "LUCAS MORAES";
        //var resultado = nomeCompleto.Where(p => p == 'A'); // Filtra apenas as letras 'A'

        // ou

        //Func<char, bool> filtro = c => c == 'A'; // Usando delegate Func para criar um filtro
        //var resultado = nomeCompleto.Where(filtro);

        // ou

        var resultado = from c in nomeCompleto where c == 'E' select c; // Usando LINQ query syntax para filtrar apenas as letras 'E'

        foreach(var letra in resultado)
        {
            Console.WriteLine(letra);
        }

        var numeros = new int[] {10, 15, 5, 4, 6, 25};
        var resNumero = numeros.Where(p => p >= 10);
        
        foreach(var num in resNumero)
        {
            Console.WriteLine(num);
        }
    }

    public void AulaOrdenacao()
    {
        var numeros = new int[] {10, 6, 5, 50, 15, 2};

        var resultado = numeros.OrderByDescending(p => p); // Ordena os números em ordem decrescecnte
        //var resultado = numeros.OrderBy(p => p); // Ordena os números em ordem crescente
        
        foreach(var num in resultado)
        {
            Console.WriteLine(num);
        }
    }

    public void AulaTake()
    {
        var numeros = new int[] {10, 6, 5, 50, 15, 2};
        var resultado = numeros.Take(3); // Pega os 3 primeiros números do array

        foreach(var num in resultado)
        {
            Console.WriteLine(num);
        }
    }

    public void AulaCount()
    {
        var numeros = new int[] {10, 6, 5, 50, 15, 2};
        var resultado = numeros.Count(); // Conta a quantidade de elementos do array
        var resultado1 = numeros.Count(p => p > 10); // Conta a quantidade de elementos do array que são maiores que 10

        Console.WriteLine(resultado);
        Console.WriteLine(resultado1);
    }

    public void AulaForstEForstOrDefault()
    {
        var numeros = new int[] {10, 6, 5, 50, 15, 2};
        var resultado = numeros.First(); // Retorna o primeiro elemento do array
        var resultado1 = numeros.First(p => p > 15); // Retorna o primeiro elemento do array que é maior que 15
        var resultado2 = numeros.FirstOrDefault(p => p > 100); // Retorna o primeiro elemento do array que é maior que 100, caso não exista retorna o valor padrão do tipo (0 para int, null para string, etc)
        var resultado3 = numeros.FirstOrDefault(p => p > 100, -99); // Retorna o primeiro elemento do array que é maior que 100, caso não exista retorna o valor padrão do tipo (0 para int, null para string, etc) e caso queira retornar outro valor padrão, basta passar como segundo parâmetro

        Console.WriteLine(resultado);
        Console.WriteLine(resultado1);
        Console.WriteLine(resultado2);
        Console.WriteLine(resultado3);
    }
}