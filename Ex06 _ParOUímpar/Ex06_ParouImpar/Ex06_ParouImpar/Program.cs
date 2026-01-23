using System.Runtime.ConstrainedExecution;
Console.WriteLine("Ex06 - Par ou Impar!");
Console.WriteLine("____________________");
Console.WriteLine();

string numero = "";

Console.WriteLine("Digite um número inteiro:");
numero = Console.ReadLine() ?? "";
int numeroConvertido = int.Parse(numero);

if (numeroConvertido % 2 == 0)
{
    Console.WriteLine($"o valor {numero} é Par");
}
else
{
    Console.WriteLine($"o valor {numero} é  Ímpar");
}

/// <summary> 
/// Ex06 — Par ou ímpar
///Ideia:
///Ler um número inteiro.
///Pergunta lógica:
///Ao dividir por 2, sobra alguma coisa?
/// </summary>
