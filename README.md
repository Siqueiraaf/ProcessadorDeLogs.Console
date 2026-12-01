# ProcessadorDeLogs.Console

Projeto desenvolvido em C# e .NET para trabalhar com processamento de arquivos de log. A ideia aqui foi criar uma aplicação de console para praticar conceitos da linguagem e entender melhor como organizar um projeto.

## Sobre o projeto

Comecei esse projeto com o objetivo de trabalhar com arquivos de log e entender melhor como posso manipular essas informações utilizando C#.
Durante o desenvolvimento, também procurei organizar o código de uma forma que não deixasse todas as responsabilidades concentradas no mesmo lugar.

## Tecnologias

- C#
- .NET

## Estrutura do projeto

```text
ProcessadorDeLogs.Console/
├── Interfaces/
├── Model/
└── Program.cs
```

## Algumas decisões durante o desenvolvimento

**Por que separei Interfaces e Model?**

Preferi deixar essas partes em diretórios diferentes para não misturar os contratos da aplicação com as estruturas de dados.

Na pasta `Interfaces`, ficam as definições dos comportamentos que os componentes podem implementar. Já em `Model`, organizo as classes que representam os dados utilizados no projeto.

**Por que escolhi uma aplicação Console?**

Escolhi o modelo Console porque, para a proposta inicial, não precisava de uma interface gráfica ou de uma aplicação web. Queria trabalhar diretamente na lógica do processamento, sem adicionar complexidade desnecessária.

**Por que manter o Program.cs separado?**

Deixei o `Program.cs` como ponto de entrada da aplicação. A intenção é manter a inicialização separada das outras partes do código, evitando colocar toda a implementação dentro dele.

## Como executar

É necessário ter o [.NET SDK](https://dotnet.microsoft.com/download) e o Git instalados.

Clone o repositório:

```bash
git clone https://github.com/Siqueiraaf/ProcessadorDeLogs.Console.git
```

Entre na pasta:

```bash
cd ProcessadorDeLogs.Console
```

Restaure as dependências:

```bash
dotnet restore
```

Execute o projeto:

```bash
dotnet run
```

## O que estou praticando

Com esse projeto, estou colocando em prática alguns conceitos que venho estudando:

- Organização de projetos em C#.
- Uso de interfaces.
- Separação de responsabilidades.
- Manipulação de arquivos.
- Desenvolvimento de aplicações com .NET.
