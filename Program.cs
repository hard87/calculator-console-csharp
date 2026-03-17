using System.Globalization;


bool deveContinuarExecutando = true;

Console.Clear();
System.Console.WriteLine("-----------------------------------");
System.Console.WriteLine("\tCalculadora - 2026");
System.Console.WriteLine("-----------------------------------");

while (deveContinuarExecutando)
{
    System.Console.WriteLine("\nDigite o primeiro número:");
    double numero1 = Convert.ToDouble(Console.ReadLine());

    System.Console.WriteLine("Digite o segundo número:");
    double numero2 = Convert.ToDouble(Console.ReadLine());

    System.Console.WriteLine("Escolha a operação:");
    System.Console.WriteLine("1 - Adição");
    System.Console.WriteLine("2 - Subtração");
    System.Console.WriteLine("3 - Multiplicação");
    System.Console.WriteLine("4 - Divisão");

    int operacao = Convert.ToInt32(Console.ReadLine());
    double resultado = 0;

    switch (operacao)
    {
        case 1:
            resultado = numero1 + numero2;
            break;
        case 2:
            resultado = numero1 - numero2;
            break;
        case 3:
            resultado = numero1 * numero2;
            break;
        case 4:
            if (numero2 != 0)
                resultado = numero1 / numero2;
            else
                System.Console.WriteLine("Erro: Divisão por zero não é permitida.");
            break;
        default:
            System.Console.WriteLine("Operação inválida.");
            continue;
    }

    System.Console.WriteLine($"Resultado: {resultado}");

    System.Console.WriteLine("\nDeseja realizar outra operação? (s/n)");
    string resposta = Console.ReadLine().ToLower();
    deveContinuarExecutando = resposta == "s";
}


