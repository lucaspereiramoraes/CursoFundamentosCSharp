namespace Modulo12;

public class TrabalhandoComExcessoes
{
    // Nesse método, se o usuário digitar 0, resultará uma Exception referente a não divisão por 0
    public void AulaGerandoException()
    {
        while(true)
        {
            Console.Write("Informe um número: ");
            var numero = Console.ReadLine();
            var resultado = 500 / int.Parse(numero);
            Console.WriteLine("Resultado: " + resultado);
        }

    }

    public void AulaTratandoException()
    {
        while(true)
        {
            try
            {
                Console.Write("Informe um número: ");
                var numero = Console.ReadLine();
                var resultado = 500 / int.Parse(numero);
                Console.WriteLine("Resultado: " + resultado);
            }
            catch (DivideByZeroException excessao) // Exception para divisão por Zero
            {
                Console.WriteLine("Ocorreu um erro de divisao: " + excessao.Message);
                Console.WriteLine("Stack: " + excessao.StackTrace);
            }
            catch (Exception excessao) // Exception para demais erros
            {
                Console.WriteLine("Ocorreu um erro: " + excessao.Message); // Exibe a mensagem do erro
                Console.WriteLine("Stack: " + excessao.StackTrace); // Exibe a pilha de execução do erro
            }
        }
    }
}