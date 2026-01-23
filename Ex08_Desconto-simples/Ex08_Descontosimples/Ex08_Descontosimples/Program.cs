using System.Runtime.ConstrainedExecution;

Console.WriteLine("Ex08 Desconto Simples!");
Console.WriteLine("----------------------");
Console.WriteLine();

string compra = "0";

Console.Write("Digite o valor da compra: ");
compra = Console.ReadLine() ?? "0";
int compraConvert = int.Parse(compra);

if (compraConvert >= 200)
{
    Console.WriteLine($"O valor da Compra foi de {compraConvert:F2} reais, desconto de 20% Aplicado!");
}
else
{ 
    Console.WriteLine($"O valor da compra foi de {compraConvert} reais, ops! não temos desconto.");
}


















///Ex08 — Desconto simples
//Ideia:
//Ler valor da compra.
//Pergunta lógica:
///O valor da compra é maior ou igual a 200?