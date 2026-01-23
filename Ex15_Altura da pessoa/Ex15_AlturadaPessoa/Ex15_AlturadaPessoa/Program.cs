Console.WriteLine("Ex15 Altura da Pessoa");
Console.Write("-------------------------");
Console.WriteLine();

string altura = "";

Console.Write("Digite a altura da pessoa em metros (ex: 1.75): ");
altura = Console.ReadLine() ?? "";
double alturaEmMetros = double.Parse(altura);

if(alturaEmMetros < 140)
{
    Console.WriteLine("A pessoa e considerada BAIXA.");
}
else if (alturaEmMetros < 180)
{
    Console.WriteLine("A pessoa e considerada MEDIA.");
}
else
{
    Console.WriteLine("A pessoa e considerada ALTA.");
}