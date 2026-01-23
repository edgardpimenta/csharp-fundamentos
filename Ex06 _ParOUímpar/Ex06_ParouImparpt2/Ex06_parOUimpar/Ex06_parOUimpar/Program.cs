Console.WriteLine("Ex06_parOUimpar!");
Console.WriteLine("----------------");
Console.WriteLine();

string numero = "";

Console.Write("Digite um número:");
numero = Console.ReadLine() ?? "";
int numeroConvertido = int.Parse(numero);

 
if  (numeroConvertido % 2 == 0)
{
    Console.WriteLine($"O número {numeroConvertido} é par.");
}

else
{
    Console.WriteLine($"O número {numeroConvertido} é ímpar.");
}