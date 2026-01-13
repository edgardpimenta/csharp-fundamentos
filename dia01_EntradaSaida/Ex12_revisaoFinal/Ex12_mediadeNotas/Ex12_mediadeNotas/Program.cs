Console.WriteLine("Revisão final | Consulta de Média de Notas");
Console.WriteLine("------------------------------------------");
Console.WriteLine();

string nome = "";
string nota1 = "";
string nota2 = "";

Console.Write("Digite o nome do aluno: ");
nome = Console.ReadLine() ?? "";

Console.Write("Digite a primeira nota: ");
nota1 = Console.ReadLine() ?? "";
double n1 = double.Parse(nota1); 

Console.Write("Digite a segunda nota: ");
nota2 = Console.ReadLine() ?? "";
double n2 = double.Parse(nota2);

double media = (n1 + n2) / 2;

Console.WriteLine($"Aluno: {nome} com a média de: {media:F2}");

//if else para verificar se o aluno tá aprovado ou reprovado.
Console.WriteLine(); // para indentar melhor visualmente
if (media > 4)
{
    Console.WriteLine($"Parabéns {nome}, você foi aprovado!");
}
else {
    Console.WriteLine($"{nome}, infelizmente não atingiu a média.");
}
