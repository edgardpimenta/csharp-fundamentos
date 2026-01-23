Console.WriteLine("Ex14 Ler o valor da Compra!");
Console.WriteLine("----------------------------");
Console.WriteLine();

string valorcompra = "";

Console.WriteLine("Digite o valor da compra:");
valorcompra = Console.ReadLine() ?? "";
decimal valor = Convert.ToDecimal(valorcompra);

if(valor >= 200)
{
 Console.WriteLine("Desconto de 15%");
}
else if (valor >= 100)
{
  Console.WriteLine("Desconto de 10%");
}
else
{
    Console.WriteLine("Não tem desconto");
}
