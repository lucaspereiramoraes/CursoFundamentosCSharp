# ProjetoAulas

Aplicação console utilizada para praticar conceitos fundamentais e intermediários de C# e .NET. O projeto reúne exemplos separados por módulos em arquivos de aula.

## Conteúdo estudado

| Arquivo | Módulo | Conteúdo |
| --- | --- | --- |
| `Aulas_Modulo_1_a_7.cs` | Módulos 1 a 7 | Revisão de fundamentos de C# |
| `Aulas_Modulo_8.cs` | Módulo 8 | Classes, propriedades, métodos estáticos, herança, classes abstratas, registros, interfaces e operadores |
| `Aulas_Modulo_9.cs` | Módulo 9 | Conversão de tipos com `Parse` e `TryParse` |
| `Aulas_Modulo_10.cs` | Módulo 10 | Manipulação de strings |
| `Aulas_Modulo_11.cs` | Módulo 11 | Trabalhando com datas e horários |
| `Aulas_Modulo_12.cs` | Módulo 12 | Geração e tratamento de exceções |
| `Auld_Modulo_13.cs` | Módulo 13 | Criação, leitura e exclusão de arquivos |
| `Aulas_Modulo_14.cs` | Módulo 14 | Consultas LINQ |

## Como escolher uma aula

O ponto de entrada está em `Program.cs`. Os exemplos normalmente estão disponíveis em métodos privados comentados.

Para ativar uma aula:

1. Descomente a chamada correspondente no método `Main`.
2. Descomente o método privado relacionado, caso esteja dentro de um bloco comentado.
3. Execute o projeto.

Exemplo atual ativo:

```csharp
TrabalhandoComLINQ();
```

Dentro desse método, uma chamada LINQ ativa é executada:

```csharp
linq.AulaForstEForstOrDefault();
```

## Exemplos por módulo

### Módulo 8

- Métodos estáticos
- Métodos de instância
- Encapsulamento
- Herança
- Classe abstrata
- Classes seladas
- Records
- Interfaces
- Operadores

### Módulo 9

- `Parse`
- `TryParse`
- Conversão de texto para tipos numéricos

### Módulo 10

- `ToLower`
- `ToUpper`
- `Substring`
- Range
- `Contains`
- `Trim`
- `StartsWith`
- `EndsWith`
- `Replace`
- `Length`

### Módulo 11

- `DateTime`
- Subtração de datas
- Adição de dias, meses e anos
- Adição de horas, minutos e segundos
- Dia da semana
- `DateOnly`
- `TimeOnly`

### Módulo 12

- Geração de exceções
- Tratamento com blocos `try/catch`

### Módulo 13

- Criação de arquivos
- Leitura de arquivos
- Exclusão de arquivos

### Módulo 14

- `Where`
- `OrderBy` e `OrderByDescending`
- `Take`
- `Count`
- `First`
- `FirstOrDefault`

## Como executar

Na pasta `ProjetoAulas`:

```powershell
dotnet run
```

Ou pela raiz do repositório:

```powershell
dotnet run --project ProjetoAulas
```

## Compilação

```powershell
dotnet build
dotnet clean
```
