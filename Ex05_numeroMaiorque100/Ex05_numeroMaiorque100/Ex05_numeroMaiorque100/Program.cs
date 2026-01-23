Console.WriteLine("Exercicio 5 numero maior que 100");
Console.WriteLine("--------------------------------");
Console.WriteLine();

string numero = "";

Console.WriteLine("Digite um numero inteiro:");
numero = Console.ReadLine() ?? "";
int numeroConvertido = int.Parse(numero);

if (numeroConvertido > 100)
{
    Console.WriteLine($"{numeroConvertido:F2} é maior que 100!");
}
else
{
    Console.WriteLine($"{numeroConvertido:F2} não é maior que 100!");
}

