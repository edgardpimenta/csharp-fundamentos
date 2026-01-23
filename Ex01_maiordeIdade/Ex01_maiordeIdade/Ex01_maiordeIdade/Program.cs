Console.WriteLine("Exercicio Maior de Idade");
Console.WriteLine("------------------------");
Console.WriteLine();

string idade = "";


Console.WriteLine("Digite sua idade:");
idade = Console.ReadLine() ?? "";
int idadeconvertida = int.Parse(idade);

if (idadeconvertida >= 18)
{ 
    Console.WriteLine("Você é maior de idade.");
}
else
{
    Console.WriteLine("Ops! Você é menor de idade.");
}
