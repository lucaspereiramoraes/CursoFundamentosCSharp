# Curso .NET

Repositório de estudos em C# e .NET contendo dois projetos console:

- [AppClientes](./AppClientes/README.md): aplicação CRUD de clientes persistida em arquivo JSON.
- [ProjetoAulas](./ProjetoAulas/README.md): exemplos práticos organizados por módulos de estudo.

## Projetos

| Projeto | Tipo | Objetivo |
| --- | --- | --- |
| `AppClientes` | Aplicação console | Cadastrar, listar, editar e excluir clientes |
| `ProjetoAulas` | Aplicação console | Demonstrar conceitos de C# e .NET |

Os projetos usam **.NET 11** e foram configurados com:

- `OutputType: Exe`
- `ImplicitUsings: enable`
- `Nullable: disable`

## Pré-requisitos

- SDK do .NET compatível com `net11.0`
- Terminal PowerShell, CMD ou terminal integrado

Verifique a instalação:

```powershell
dotnet --info
```

## Executando os projetos

Entre na pasta do projeto desejado e execute:

```powershell
cd AppClientes
dotnet run
```

```powershell
cd ProjetoAulas
dotnet run
```

Também é possível executar pelo diretório raiz:

```powershell
dotnet run --project AppClientes
dotnet run --project ProjetoAulas
```

## Compilando e limpando

Dentro da pasta de um projeto:

```powershell
dotnet build
dotnet clean
```

Para compilar o projeto listado na solução:

```powershell
dotnet build Curso.slnx
```

> Observação: `Curso.slnx` atualmente adiciona apenas `ProjetoAulas`. Execute `AppClientes` diretamente pela pasta do projeto ou adicione-o à solução, se necessário.

## Estrutura

```text
Curso/
├── AppClientes/
│   ├── Program.cs
│   ├── Cliente.cs
│   ├── ClienteRepository.cs
│   ├── clientes.txt
│   └── AppClientes.csproj
├── ProjetoAulas/
│   ├── Aulas_Modulo_1_a_7.cs
│   ├── Aulas_Modulo_8.cs
│   ├── Aulas_Modulo_9.cs
│   ├── Aulas_Modulo_10.cs
│   ├── Aulas_Modulo_11.cs
│   ├── Aulas_Modulo_12.cs
│   ├── Auld_Modulo_13.cs
│   ├── Aulas_Modulo_14.cs
│   ├── Program.cs
│   └── ProjetoAulas.csproj
├── Curso.slnx
├── ComandosDotnet.txt
└── README.md
```
