using Cadastro;
using Conversores;
using Modulo10;
using Modulo11;

public class Program
{
    static void Main(string[] args)
    {
        /*var produto = new Cadastro.Produto(); // Instanciando método
        produto.SetId(1); // Atribuindo valor ao id
        produto.Descricao = "Teclado"; // Atribuindo valor a decrição
        
        produto.ImprimirDescricao();
        Console.WriteLine(produto.Estoque); // Chamando atributo Estoque atraves do metodo construtor Produto

        var produto1 = new Cadastro.Produto();
        produto1.SetId(2);
        produto1.Descricao = "Monitor";

        produto1.ImprimirDescricao();
        Console.WriteLine(produto1.GetId());

        // Chamando método estatico sem necessidade de instanciação
        var resultado = Cadastro.Calculos.SomarNumeros(5, 10);
        Console.WriteLine(resultado);*/


        //Instanciando a classe Funcionário

        /*var funcionario = new Cadastro.Funcionario(); // Classe Funcionario  que herdou dados da classe PessoaFisica
        {
            funcionario.CPF = "123.456.789-10";
            
            funcionario.matricula = "154027";

            funcionario.id = 1;
            funcionario.rua = "Av Pe Cicero";
            funcionario.cidade = "Juazeiro do Norte";
            funcionario.cep = "63000-000";

            // Chamando metodo ImprimirDados
            funcionario.ImprimirCPF();
            funcionario.ImprimirMatricula();
            funcionario.ImprimirDados();
        }*/


        // Chamando o metodo da classe selada

        /*AulaClasseSelada();*/

        // Chamando o método Classe AbstraTA

        /*AulaClasseAbstrata();*/

        // Chamando método da aula Record

        /*AulaRecord();*/

        // Chamando o método Aula interface

        /*AulaInterface();*/

        // Chamando o método Conversores (Parse)

        /*AulaConversoresParse();*/

        // Chamando o método conversores (TryParse)

        /*AulaConversoresTryParse();*/

        // Chamando o método To Lower

        /*AulaStringToLower();*/

        // Chamando o método To Upper

        /*AulaStringToUpper();*/

        // Chamando o método Substring

        /*AulaSubstring();*/

        // Chamando o metodo Range

        /*AulaRange();*/

        // Chamando o método Contains

        /*AulaContains();*/

        // Chamando o método Trim

        /*AulaTrim();*/

        // Chamando o método StartsWith / EndsWith

        /*AulaStartsWithEndsWith();*/

        //Chamando o método Replace

        /*AulaReplace();*/

        // Chamando o método Length

        /*AulaLength();*/

        // Chamando método trabalhando com datas

        // TrabalhandoComDatas();

        // Chamando método trabalhando com excessoes

        // TrabalhandoComExcessoes();

        // Chamando o método trabalhando com arquivos

        // TrabalhandoComArquivos();

        TrabalhandoComLINQ();


    }


    // Instanciando classe selada (obs: não se pode criar um método dentro de outro)
    /*private static void AulaClasseSelada()
    {
        var configuracao =  new Cadastro.Configuracao
        {
            Host = "localhost"
        };
        Console.WriteLine(configuracao.Host);
    } */


    // Aula Classe abstrata

    /*private static void AulaClasseAbstrata()
    {
        var cachorro = new Cadastro.Cachorro();
        cachorro.Nome = "Bob";
        cachorro.ImprimirDados();

    }*/


    // Aula Record

    // Método para comparar se os objetos são iguais, mesmo que sejam instanciados em referências diferentes
    /*private static void AulaRecord()
    {
        // Instanciando record com construtor padrão
        var curso1 = new Cadastro.Curso {Id = 1, Descricao = "Curso"};
        var curso2 = new Cadastro.Curso {Id = 1, Descricao = "Curso"};

        Console.WriteLine(curso1 == curso2);
        
        // Instanciando record com construtor posicional
        var aula1 = new Cadastro.Aula (1, "Curso");
        var aula2 = new Cadastro.Aula (1, "Curso");

        Console.WriteLine(aula1 == aula2);

        // Instanciando record com construtor posicional e usando o with para criar um novo objeto com base no primeiro
        var cursoTeste1 = new Cadastro.CursoTeste (1, "Curso Teste");
        var cursoTeste2 = cursoTeste1 with {Id = 2, Descricao = "Novo Curso Teste"};

        Console.WriteLine(cursoTeste1.Descricao);
        Console.WriteLine(cursoTeste2.Descricao);
    }*/


    // Aula Interface

    // Método para instanciar a interface e chamar os métodos das classes que implementam a interface
    /*private static void AulaInterface()
    {
        // Instanciando a interface e chamando os métodos das classes que implementam a interface
        var notificacaocliente = new Cadastro.NotificacaoCliente();
        notificacaocliente.Notificar();
        notificacaocliente.NotificarOutros();

        // Instanciando a interface diretamente e chamando os métodos das classes que implementam a interface
        Cadastro.INotificacao notificacaofuncionario = new Cadastro.NotificacaoFuncionario();
        notificacaofuncionario.Notificar();
    }*/


    // Aula Conversores (Parse)

    /*private static void AulaConversoresParse()
    {
        var conversores = new Conversores.Conversor();
        conversores.ConvertAndParse();
    }*/


    // Aula Conversores (TryParse)

    /*private static void AulaConversoresTryParse()
    {
        var conversores = new Conversores.Conversor();
        conversores.AulaTryParse();
    }*/


    // Aula Strings (To Lower)

    /*private static void AulaStringToLower()
    {
        var converterMinusculo = new Modulo10.TrabalhandoComStrings();
        converterMinusculo.ConvertendoParaMinusculo();
    }*/


    // Aula Strings (To Upper)

    /*private static void AulaStringToUpper()
    {
        var converterMaiusculo = new Modulo10.TrabalhandoComStrings();
        converterMaiusculo.ConvertendoParaMaiusculo();
    }*/


    // Aula Substring

    /*private static void AulaSubstring()
    {
        var chamasubstring = new Modulo10.TrabalhandoComStrings();
        chamasubstring.MetodoSubstring();
    }*/


    // Aula Range

    /*private static void AulaRange()
    {
        var chamaRange = new Modulo10.TrabalhandoComStrings();
        chamaRange.MetodoRange();
    }*/


    // Aula Contains

    /*private static void AulaContains()
    {
        var contains = new Modulo10.TrabalhandoComStrings();
        contains.MetodoContain();
    }*/


    //Aula Trim

    /*private static void AulaTrim()
    {
        var trim = new Modulo10.TrabalhandoComStrings();
        trim.MetodoTrim();
    }*/


    // Aula StartsWith / EndsWith

    /*private static void AulaStartsWithEndsWith()
    {
        var startEnd = new Modulo10.TrabalhandoComStrings();
        startEnd.MetodoStartWwithEndWith();
    }*/


    // Aila Replace
    
    /*private static void AulaReplace()
    {
        var replace = new Modulo10.TrabalhandoComStrings();
        replace.MetodoReplace();
    }*/


    // Aula Length

    /*private static void AulaLength()
    {
        var lengt = new Modulo10.TrabalhandoComStrings();
        lengt.MetodoLength();
    }*/


    // Trabalhando com datas
    /*private static void TrabalhandoComDatas()
        {
            var datas = new Modulo11.Datas();

            //datas.AulaDateTime();
            //datas.AulaSubtraindoDatas();
            //datas.AulaAddDiaMesAno();
            //datas.AulaAddHoraMinutoSegundo();
            //datas.AulaDiaDaSemana();
            //datas.AulaDateOnly();
            //datas.AulaTimeOnly();
        }*/

    
    // Trabalhando com Excessoes

    /*private static void TrabalhandoComExcessoes()
    {
        var excessoes = new Modulo12.TrabalhandoComExcessoes();
        //excessoes.AulaGerandoException();
        //excessoes.AulaTratandoException();
    }*/


    // Trabalhando com arquivos

    /*private static void TrabalhandoComArquivos()
    {
        var arquivo = new Modulo13.TrabalhandoComArquivos();
        //arquivo.AulaCriandoArquivo();
        //arquivo.AulaLendoArquivo();
        //arquivo.AulaExcluindoArquivo();
    }*/


    // Trabalhando com LINQ

    private static void TrabalhandoComLINQ()
    {
        var linq = new Modulo14.TrabalhandoComLINQ();
        //linq.AulaWhere();
        //linq.AulaOrdenacao();
        //linq.AulaTake();
        //linq.AulaCount();
        linq.AulaForstEForstOrDefault();
    }
}