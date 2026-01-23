Console.WriteLine("Ex07 Pode entrar no Evento?");
Console.WriteLine("---------------------------");
Console.WriteLine();

//Vamos criar um programando seguindo a logica que seja uma boate e uma criança não pode entrar na boate.

string idade = "";

Console.Write("Digite a sua idade:");
idade = Console.ReadLine() ?? "";
int idadeConvert = int.Parse(idade);

if (idadeConvert >= 18)
{
    Console.WriteLine($"Você tem {idadeConvert} anos, pode entrar na boate!");
}
else
{
    Console.WriteLine($"Você tem {idadeConvert} anos, não pode entrar na boate!");
}
