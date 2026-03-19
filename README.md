## Calculadora Console

Projeto simples em C# para treinar entrada/saída no console e conceitos básicos de controle de fluxo.

### Tecnologias
- .NET Core
- Visual Studio Code IDE

### Pré-requisitos
1. Instalar o [.NET SDK 9](https://dotnet.microsoft.com/en-us/download/dotnet/9.0).
2. Ter um terminal (cmd, PowerShell, bash) e acesso ao repositório clonado.

### Como executar
```bash
dotnet restore
dotnet build
dotnet run --project Calculadora.ConsoleApp.csproj
```

O programa:
1. Solicita dois números e a operação desejada (adição, subtração, multiplicação ou divisão).
2. Calcula o resultado e exibe no console.
3. Pergunta se deseja repetir a operação; responda `s` para continuar.

### Exemplo rápido
```
Digite o primeiro número:
10
Digite o segundo número:
5
Escolha a operação:
1 - Adição
Resultado: 15
Deseja realizar outra operação? (s/n)
s
```

### Estrutura
- `Program.cs`: loop principal com seleção por `switch`, validação simples de divisão por zero e leitura de entradas.

### Próximos passos sugeridos

-  Validar entradas (números, operação e resposta de continuação) e reagir adequadamente.

### Licença
- Sem licença explícita definida; ajuste conforme necessário antes de redistribuir.
