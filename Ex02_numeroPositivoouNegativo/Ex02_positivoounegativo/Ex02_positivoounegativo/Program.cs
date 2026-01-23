Console.WriteLine("Exercicio Numero Positivo ou Negativo");
Console.WriteLine("-------------------------------------");
Console.WriteLine();

string numero = "";

Console.Write("Digite um número:");
numero = Console.ReadLine() ?? "";
int numeroConvertido = int.Parse(numero); // convertendo a string para um numero inteiro 

if (numeroConvertido > 0)
{
   Console.WriteLine("O número é positivo."); 
}
else
{
    Console.WriteLine("O número é negativo.");
}

Console.ReadKey();