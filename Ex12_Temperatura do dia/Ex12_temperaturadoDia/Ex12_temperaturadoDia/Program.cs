using System.Runtime.ConstrainedExecution;

Console.WriteLine("Ex12 Temperatura do Dia!");
Console.WriteLine("-------------------------");
Console.WriteLine();

string temperatura = "";

Console.Write("Digite a temperatura do dia em graus Celsius:");
temperatura = Console.ReadLine() ?? "0";
int tempEmGraus = int.Parse(temperatura);

if (tempEmGraus < 21)
{
    Console.WriteLine($"Está frio hoje. {tempEmGraus}°C");
}
else if (tempEmGraus > 25)
{
    Console.WriteLine($"Está quente hoje. {tempEmGraus}°C");
}
else
{
    Console.WriteLine($"Está agradável hoje. {tempEmGraus}°C");
}

