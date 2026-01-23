using System.Runtime.ConstrainedExecution;

Console.WriteLine("Ex10_FaixaEtaria");
Console.WriteLine("----------------");
Console.WriteLine();

string idade = "";

Console.Write("Digite a sua idade: ");
idade = Console.ReadLine() ?? "";
int idadeconvert = int.Parse(idade);

if (idadeconvert < 12)
{
    Console.WriteLine($"Você tem {idadeconvert} anos, você é menor de idade!");
}
else if (idadeconvert > 13 && idadeconvert < 18)
{
    Console.WriteLine($"Você tem {idadeconvert} anos, você é adoslecente!");
}
else 
{
    Console.WriteLine($"Você tem {idadeconvert} anos, você é adulto!");
}
