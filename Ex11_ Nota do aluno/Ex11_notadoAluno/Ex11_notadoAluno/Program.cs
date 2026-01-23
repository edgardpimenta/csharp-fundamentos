using System.Runtime.ConstrainedExecution;

Console.WriteLine("Ex11_Nota do Aluno!");
Console.WriteLine("-------------------");
Console.WriteLine();

string notaaluno = "";

Console.WriteLine("Digite a nota do aluno (0 a 10): ");
notaaluno = Console.ReadLine() ?? "0";
int nota = int.Parse(notaaluno);

if (nota >= 0 && nota <=4)
{
    Console.WriteLine($"O aluno tirou {nota:f2}, está reprovado.");
}
else if (nota == 4 && nota < 5)
{
    Console.WriteLine($"O aluno tirou {nota:f2}, está de recuperação.");
}
else
{
    Console.WriteLine($"O aluno tirou {nota:f2} está aprovado.");
}

















//Ex11 — Nota do aluno
//Ideia:
//Ler a nota do aluno (0 a 10).
//Pergunta lógica:
//Está reprovado?
//Está em recuperação?
//Está aprovado?
