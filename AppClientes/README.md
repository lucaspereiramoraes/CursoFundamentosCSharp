# AppClientes

Aplicação console em C# criada para praticar os conhecimentos aprendidos durante o curso. Ela permite o cadastro e o gerenciamento de clientes, mantendo os dados em memória durante a execução e persistindo-os em um arquivo JSON local ao sair da aplicação.

## Funcionalidades

- Cadastrar cliente
- Exibir todos os clientes
- Editar um cliente pelo código
- Excluir um cliente pelo código
- Salvar os dados em arquivo
- Carregar os dados existentes na inicialização

## Dados do cliente

Cada cliente possui:

| Campo | Tipo | Descrição |
| --- | --- | --- |
| `Id` | `int` | Código gerado pela aplicação |
| `Nome` | `string` | Nome do cliente |
| `DataNascimento` | `DateOnly` | Data de nascimento |
| `CadastradoEm` | `DateTime` | Data e hora do cadastro ou da última alteração |
| `Desconto` | `decimal` | Percentual de desconto |

## Menu

Ao executar o programa, o menu apresenta:

```text
1 - Cadastrar Cliente
2 - Exibir Clientes
3 - Editar Cliente
4 - Excluir Cliente
5 - Sair
```

Os dados são gravados automaticamente na opção **Sair**.

## Persistência

O arquivo utilizado é `clientes.txt`, localizado na pasta do projeto. Ele contém uma lista serializada em JSON.

Exemplo de estrutura:

```json
[
  {
    "Id": 1,
    "Nome": "Lucas Moraes",
    "DataNascimento": "1995-09-04",
    "CadastradoEm": "2026-12-12T09:56:00.822823-03:00",
    "Desconto": 10
  }
]
```

Se o arquivo não existir, a aplicação inicia com uma lista vazia. Ao encerrar pela opção **Sair**, os dados são criados ou atualizados no arquivo.

## Como executar

Na pasta `AppClientes`:

```powershell
dotnet run
```

Ou pela raiz do repositório:

```powershell
dotnet run --project AppClientes
```

## Compilação

```powershell
dotnet build
dotnet clean
```

## Estrutura do código

- `Program.cs`: menu principal e controle das opções.
- `Cliente.cs`: modelo de dados do cliente.
- `ClienteRepository.cs`: cadastro, edição, exclusão, listagem e persistência.
- `clientes.txt`: armazenamento JSON dos clientes.
