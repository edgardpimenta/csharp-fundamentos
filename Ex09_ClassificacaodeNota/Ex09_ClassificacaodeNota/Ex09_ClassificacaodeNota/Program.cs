using System.Runtime.ConstrainedExecution;

Console.WriteLine("Ex9 Classificacao de Notas!");
Console.WriteLine("---------------------------");
Console.WriteLine();

string nota = "";

Console.Write("Digite uma nota:");
nota = Console.ReadLine() ?? "";
int notaconvert = int.Parse(nota);

if (notaconvert >= 7)
{
    Console.WriteLine($"Parabéns sua nota é {notaconvert}, Aprovado!");
}
else if (notaconvert >= 5)
{
    Console.WriteLine($"Ops!, Você está de Recuperação sua nota é {notaconvert}");
}
else
{
Console.WriteLine($"Infelizmente você está Reprovado sua nota é {notaconvert}");
}



///Ideia:
//Ler nota.
//Pergunta lógica:
////É maior ou igual a 7?
//Senão, é maior ou igual a 5?