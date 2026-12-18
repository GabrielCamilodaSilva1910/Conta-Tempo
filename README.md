# Conta tempo

Um temporizador (contagem regressiva) simples para Windows, feito em C# com Windows Forms. Você digita o tempo em segundos, clica em **Iniciar** e o programa mostra o tempo restante em horas, minutos e segundos. Quando chega a zero, ele exibe um alerta.

## Download

Baixe o executável na aba [Releases](https://github.com/GabrielCamilodaSilva1910/Conta-tempo/releases/latest). É um arquivo único, sem instalador. Para rodar, basta ter o **.NET 6 Desktop Runtime** instalado (veja abaixo).

## Como usar

1. **Instale o .NET 6 Desktop Runtime (x64)**, se o seu Windows ainda não tiver. Baixe na [página oficial da Microsoft](https://dotnet.microsoft.com/download/dotnet/6.0), na seção *.NET Desktop Runtime*. O .NET 6 já saiu do período de suporte da Microsoft, mas o instalador continua disponível.
2. **Baixe o executável** na aba Releases e abra o arquivo.
3. **Digite o tempo em segundos**, usando apenas números (por exemplo, `90` para um minuto e meio).
4. Clique em **Iniciar**. O texto "Tempo Restante" é atualizado a cada segundo.
5. Para interromper antes do fim, clique em **Parar** (o mesmo botão).
6. Ao chegar a zero, uma janela avisa **"Tempo acabou!"**.

### Aviso do Windows SmartScreen

Ao abrir o programa pela primeira vez, o Windows pode mostrar a tela azul **"O Windows protegeu seu computador"**. Isso acontece porque o executável não tem assinatura digital (o certificado é pago) e ainda é um arquivo pouco conhecido, e não indica que ele seja malicioso.

Para continuar, clique em **Mais informações** e depois em **Executar assim mesmo**.

Se preferir não confiar no executável pronto, todo o código-fonte está neste repositório e você pode compilar o programa você mesmo (veja [Como Compilar](#como-compilar)).

## Funcionalidades

* **Contagem regressiva** a partir de um valor em segundos.
* **Tempo restante** exibido em `hh:mm:ss`, atualizado a cada segundo.
* **Iniciar / Parar** no mesmo botão.
* **Alerta** quando o tempo acaba.

## Tecnologias Utilizadas

* **Linguagem:** C#
* **Framework:** .NET 6 (`net6.0-windows`) com Windows Forms
* **Dependências externas:** nenhuma
* **Plataforma:** Windows

## Como Compilar

Você precisa do Visual Studio 2022 ou do SDK do .NET (6 ou superior) instalado.

```bash
dotnet build "Conta tempo.sln" -c Release
dotnet run --project "src/Conta tempo.csproj" -c Release
```

Ou abra o arquivo `Conta tempo.sln` no Visual Studio e execute o projeto.

Para rodar o programa compilado em outro computador, é preciso ter o **.NET 6 Desktop Runtime** instalado.

### Gerar um executável único

```bash
dotnet publish "src/Conta tempo.csproj" -c Release -r win-x64 --self-contained false -p:PublishSingleFile=true -p:DebugType=none
```

O resultado fica em `src/bin/Release/net6.0-windows/win-x64/publish/`. O `-p:DebugType=none` evita que o caminho da pasta onde você compilou fique gravado no executável.

## Estrutura do Projeto

```text
├── Conta tempo.sln            # Solução do Visual Studio
├── LICENSE                    # Licença MIT do projeto
├── README.md                  # Documentação do projeto
└── src/
    ├── Conta tempo.csproj     # Projeto (.NET 6, Windows Forms)
    ├── Program.cs             # Ponto de entrada
    ├── Form1.cs               # Lógica da janela (contagem e botão)
    ├── Form1.Designer.cs      # Layout da janela (gerado pelo designer)
    ├── Form1.resx             # Recursos da janela (inclui o ícone)
    └── tempo-de-entrega.ico   # Ícone do aplicativo
```

## Licença

Este projeto é distribuído sob a licença MIT.
