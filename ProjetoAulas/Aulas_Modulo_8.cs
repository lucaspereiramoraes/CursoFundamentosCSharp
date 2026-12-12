// Usando namespace de forma clássica

namespace Cadastro
{
    // Criando classe estática
    public static class Calculos
    {
        public static int SomarNumeros (int a, int b)
        {
            return a + b;
        }
    }
    // Criando classe não estática
    public class Produto
    {
        // Criando atributos da classe
        private int Id;
        public string Descricao { get; set; }

        public readonly int Estoque; // Criando atributo que permite somente leitura (apenas get)

        // Criando construtor da classe Produto para uso do atributo Estoque
        public Produto()
        {
            Estoque = 1;
        }

        // Criando método para impressão dos valores
        public void ImprimirDescricao()
        {
            Console.WriteLine(GetId() + " - " + Descricao);
        }

        // Criando métodos getters e setters
        public void SetId(int id)
        {
            Id = id;
        }

        public int GetId()
        {
            return Id;
        }
    }

    // CONCEITO DE HERANÇA
    // Criando uma classe pessoa
    public class Pessoa
    {
        // Determinando atributos
        public int id {get; set;}
        public string rua {get; set;}
        public string cidade {get; set;}
        public string cep {get; set;}

        public void ImprimirDados()
        {
            Console.WriteLine("Código: " + id);
            Console.WriteLine("Rua: " + rua);
            Console.WriteLine("Cidade: " + cidade);
            Console.WriteLine("Cep: " + cep);
        }
    }

    public class PessoaFisica : Pessoa // Classe PessoaFisica herdando atributos da classe Pessoa
    {
        public string CPF {get; set;}

        public void ImprimirCPF()
        {
            Console.WriteLine("CPF: " + CPF);
        }
    }

    public class Funcionario : PessoaFisica // Subclasse herdando da classe PessoaFisica
    {
        public string matricula { get; set; }

        public void ImprimirMatricula()
        {
            Console.WriteLine("Matricula: " + matricula);
        }
    }


    // Classe selada (nenhuma outra classe pode herdar seus comportamentos ou atributos)

  public sealed class Configuracao
    {
        public string Host { get; set; }
    }


    // Classe Abstrasta

    public abstract class Animal
    {
        public string Nome { get; set; }

        public abstract string GetInformacoes();
        public void ImprimirDados()
        {
            Console.WriteLine("Nome do animal: " + Nome);
            Console.WriteLine("Informações " + GetInformacoes());
        }
    }

    // Criando classe Cachorro e herdando a classe animal
    public class Cachorro : Animal
    {
        public override string GetInformacoes() // Implementando o método para passar informações dessa classe
        {
            return "Cachorro é um bom amigo!";
        }
    }


    // Record

    // Uso do record para criar uma classe que não pode ser herdada, mas que permite a comparação de objetos instanciados em referências diferentes
    public record Curso
    {
        public int Id { get; set; }
        public string Descricao { get; set; }
        
        // Método necessário para comparar se os objetos são iguais, caso não use o record
        /*public override bool Equals(object? obj)
        {
            if (obj == null) return false;
            if (obj is Curso curso)
            {
                return Id == curso.Id && Descricao == curso.Descricao;
            }
            return base.Equals(obj);
        }

        public static bool operator == (Curso a, Curso b)
        {
            return a.Equals(b);
        }

        public static bool operator != (Curso a, Curso b)
        {
            return !(a == b);
        }*/
    }

    // Criando record com construtor posicional
    public record Aula(int Id, string Descricao);

    // Criando record com construtor posicional e usando o with para criar um novo objeto com base no primeiro
    public record CursoTeste(int Id, string Descricao);


    // Interface

    // Criando interface que será implementada pelas classes NotificacaoCliente e NotificacaoFuncionario
    public interface INotificacao
    {
        string Descricao { get; set; }
        
        void Notificar();
    }

    public class NotificacaoCliente : INotificacao
    {
        public string Descricao { get; set; }

        public void Notificar()
        {
            Console.WriteLine("Notificando cliente");
        }

        public void NotificarOutros()
        {
            Console.WriteLine("Notificando outros clientes");
        }
    }

    public class NotificacaoFuncionario : INotificacao
    {
        public string Descricao { get; set; }

        public void Notificar()
        {
            Console.WriteLine("Notificando funcionário");
        }

        public void NotificarOutros()
        {
            Console.WriteLine("Noticando outros clientes");
        }
    }
}


