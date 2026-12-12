/*Console.WriteLine("Primeiro programa em C#"); // Console.WriteLine é um método que escreve uma mensagem no console

int idade = 31; // int é um tipo de dado inteiro
Console.WriteLine(idade);
string nomePessoa = "Lucas Moraes"; // string é um tipo de dado texto
Console.WriteLine(nomePessoa);
decimal valor = 200.99m; // decimal é um tipo de dado numérico com maior precisão
double valorDouble = 200.99; // double é um tipo de dado numérico com precisão menor que decimal
float valorFloat = 200.99f; // float é um tipo de dado numérico com precisão menor que double
Console.WriteLine(valor);
Console.WriteLine(valorDouble);
Console.WriteLine(valorFloat);
var idadeNova = 32; // var é uma variável que o compilador define o tipo de dado automaticamente
Console.WriteLine(idadeNova);
char flag = 'y'; // char é um tipo de dado que armazena um único caractere
Console.WriteLine(flag);
bool ativo = true; // bool é um tipo de dado que armazena verdadeiro ou falso
Console.WriteLine(ativo);

const string descricao = "Curso CSHARP"; // constante não pode ser alterada
Console.WriteLine(descricao);


// Operadores Aritméticos

int numero1 = 10;
var numero2 = 2;

int soma = numero1 + numero2;
Console.WriteLine(soma);

int subtracao = numero1 - numero2;
Console.WriteLine(subtracao);

int multiplicacao = numero1 * numero2;
Console.WriteLine(multiplicacao);

int divisao = numero1 / numero2;
Console.WriteLine(divisao);


// Operadores Relacionais

int numero3 = 10;
var numero4 = 2;

bool igual = numero3 == numero4; // == é o operador relacional de igualdade
Console.WriteLine(igual);

bool maior = numero3 > numero4; // > é o operador relacional de maior que
Console.WriteLine(maior);

bool menor = numero3 < numero4; // < é o operador relacional de menor que
Console.WriteLine(menor);

bool maiorOuIgual = numero3 >= numero4; // >= é o operador relacional de maior ou igual que
Console.WriteLine(maiorOuIgual);

bool menorOuIgual = numero3 <= numero4; // <= é o operador relacional de menor ou igual que
Console.WriteLine(menorOuIgual);

bool diferente = numero3 != numero4; // != é o operador relacional de diferente
Console.WriteLine(diferente);


//Operadores Lógicos

int numero5 = 10;
var numero6 = 2;

bool valido = numero5 > numero6 && 6 > 7; // && é o operador lógico "AND"
Console.WriteLine(valido);

bool valido2 = numero5 > numero6 || 6 > 7; // || é o operador lógico "OR"
Console.WriteLine(valido2);

bool valido3 = !(numero5 > numero6); // ! é o operador lógico "NOT"
Console.WriteLine(valido3);


// Operador ternario

bool estaAtivo = true;
string status = estaAtivo ? "Cadastro ativo" : "Cadastro inativo"; // ? é o operador ternário, que verifica se a condição é verdadeira ou falsa
Console.WriteLine(status);


// Criando uma função que retorna um valor
var nome = nomeCompleto();
Console.WriteLine(nome);

string nomeCompleto()
{
    string primeiroNome = "Lucas";
    string segundoNome = "Moraes";
    return primeiroNome + " " + segundoNome;
}

void escreverNome() // Criando uma função que não retorna um valor
{
    string primeiroNome = "Wanessa";
    string segundoNome = "Pereira";
    Console.WriteLine(primeiroNome + " " + segundoNome);
}
escreverNome();


// Chamando a função somaValores e armazenando o resultado
var resultadoSoma = somaValores(10, 2); // Passando parametros para a função
Console.WriteLine(resultadoSoma);

int somaValores(int a, int b)
{
    return a + b;
}


var resultadoNomeIdade = nomeIdade("Lucas Moraes", 31);
Console.WriteLine(resultadoNomeIdade);

string nomeIdade(string nome, int idade)
{
    return "Meu nome é " + nome + " e tenho " + idade + " anos de idade.";
}


// Coleções


// ArrayList

using System.Collections; // Importando a biblioteca System.Collections para utilizar a classe ArrayList

var arrayList = new ArrayList(); // Criando um ArrayList, que é uma coleção de objetos que podem ser de tipos diferentes
arrayList.Add(1); // 0
arrayList.Add("Lucas"); // 1
arrayList.Add(true); // 2

Console.WriteLine(arrayList[1]); // Acessando o elemento do ArrayList na posição 1, que é "Lucas"

arrayList.RemoveAt(0); // Removendo o elemento do ArrayList na posição 0, que é 1
arrayList.Clear(); // Limpando o ArrayList, removendo todos os elementos

foreach (var item in arrayList) // Percorrendo o ArrayList com um loop foreach
{
    Console.WriteLine(item); // Percorrendo o ArrayList e imprimindo cada elemento
}

// Array tipado

var arrayTipadoNumero = new int[3]; // Criando um array tipado de números inteiros com 3 elementos
arrayTipadoNumero[0] = 1;
arrayTipadoNumero[1] = 2;
arrayTipadoNumero[2] = 3;

Array.Resize(ref arrayTipadoNumero, 5); // Redimensionando o array tipado para 5 elementos

foreach (var item in arrayTipadoNumero)
{
    Console.WriteLine(item); // Percorrendo o array tipado e imprimindo cada elemento
}


var arrayTipadoString = new string[2]; // Criando um array tipado de strings com 2 elementos
arrayTipadoString[0] = "Lucas";
arrayTipadoString[1] = "Moraes";

foreach (var item in arrayTipadoString)
{
    Console.WriteLine(item); // Percorrendo o array tipado e imprimindo cada elemento
}


// Lista genérica

var lista = new List<string>(10)
{
    "Lucas",
    "Pereira",
    "Moraes"
};

var nomeLista = lista[2];
Console.WriteLine(nomeLista);

foreach (var item in lista)
{
    Console.WriteLine(item);
}


// Dicionário

var dicionario = new Dictionary<int, string>()
// Formas de atribuir keys ao dicionário
{
    {1, "Curso"},
    {2, "C#"}
};
dicionario.Add(3, "Lucas");
dicionario[4] = "Pereira";

var nomeDicionario = dicionario[4]; // Acesso ao dicionario através da key
Console.WriteLine(nomeDicionario);

foreach (var item in dicionario)
{
    Console.WriteLine(item.Key); // Para exibir as keys do dicionario ou item.value para exibir os values
}


// Queue (Fila)
// Regra: FIFO - Primeiro a entrar é o primeiro a sair

var queue = new Queue<string>();

// Enqueue = Entrar na fila (sempre no final)
queue.Enqueue("Lucas");
queue.Enqueue("Wanessa");

// Peek = Só olhar quem é o próximo, SEM tirar da fila
var nome = queue.Peek();
Console.WriteLine("Próximo da fila: " + nome);
Console.WriteLine("Ainda tem " + queue.Count + " pessoas na fila.\n");

// Dequeue = Atender e TIRAR da fila (sempre do começo)
var atendido = queue.Dequeue();
Console.WriteLine("Atendido agora: " + atendido);
Console.WriteLine("Agora restam " + queue.Count + " pessoas na fila.\n");

// Olhando quem ficou na fila
var proximo = queue.Peek();
Console.WriteLine("Próximo da fila agora: " + proximo);


// Stack (Pilha)
// Regra: LIFO - Último a entrar é o primeiro a sair

var stack = new Stack<string>();

// Push = Colocar no topo da pilha
stack.Push("Lucas");
stack.Push("Wanessa");

// Peek = Só olhar quem está no topo, SEM tirar
var nome = stack.Peek();
Console.WriteLine("Topo da pilha: " + nome);
Console.WriteLine("Ainda tem " + stack.Count + " pessoas na pilha.\n");

// Pop = Tirar do topo da pilha
var removido = stack.Pop();
Console.WriteLine("Removido agora: " + removido);
Console.WriteLine("Agora restam " + stack.Count + " pessoas na pilha.\n");

// Olhando quem ficou no topo
var proximo = stack.Peek();
Console.WriteLine("Topo da pilha agora: " + proximo);


// Estruturas condicioonais (If / Else if / Else)

var diaDaSemana = 14;
if (diaDaSemana == 1)
{
    Console.WriteLine("Hoje é Domingo");
}
else if (diaDaSemana == 2)
{
    Console.WriteLine("Hoja é Segunda-feira");
}
else if (diaDaSemana == 3)
{
    Console.WriteLine("Hoja é Terça-feira");
}
else if (diaDaSemana == 4)
{
    Console.WriteLine("Hoja é Quarta-feira");
}
else if (diaDaSemana == 5)
{
    Console.WriteLine("Hoja é Quinta-feira");
}
else if (diaDaSemana == 6)
{
    Console.WriteLine("Hoja é Sexta-feira");
}
else if (diaDaSemana == 7)
{
    Console.WriteLine("Hoja é Sábado");
}
else
{
    Console.WriteLine("Dia da semana inválido");
}


// Switch

var diaDaSemana = 1;
switch(diaDaSemana)
{
    case 1:
        Console.WriteLine("Hoje é Domingo");
        break;
    case 2:
        Console.WriteLine("Hoje é Segunda-feira");
        break;
    case 3:
        Console.WriteLine("Hoje é Terça-feira");
        break;
    case 4:
        Console.WriteLine("Hoje é Quarta-feira");
        break;
    case 5:
        Console.WriteLine("Hoje é Quinta-feira");
        break;
    case 6:
        Console.WriteLine("Hoje é Sexta-feira");
        break;
    case 7:
        Console.WriteLine("Hoje é Sábado");
        break;
    default:
        Console.WriteLine("Dia da semana inválido");
        break;
}


// Lcaço de repetição For

var lista = new List<string>() {"Python", "Java", "C#"};

for (var i=0; i < lista.Count; i++) // Percorrendo a lista com um loop for
{
    var nome = lista[i];
    Console.WriteLine(nome);
}


// ForEach

var lista = new List<string>() {"Python", "Java", "C#"};

foreach (var item in lista) // Percorrendo a lista com um loop foreach
{
    Console.WriteLine(item);
}

foreach (var letra in "Lucas")
{
    Console.WriteLine(letra);
}


// Loop While / Do While

var i = 2;
while(i < 3) // Primeiro verifica a condição, se for verdadeira executa o bloco de código
{
    Console.WriteLine("var i = " + i);
    i++;
}

var j = 10;
do // Primeiro executa o bloco de código, depois verifica a condição
{
    Console.WriteLine("var j = " + j);
    j++;
} while (j < 3);


// Break e Continue

var i = 0;
while (i < 5)
{
    if (i < 2)
    {
        Console.WriteLine("Continuando...");
        i++;
        continue;
    }

    Console.WriteLine("var i = " + i);
    i++;

    if (i == 2)
    {
        Console.WriteLine("var i = 2, então parei");
        break;
    }
}*/


