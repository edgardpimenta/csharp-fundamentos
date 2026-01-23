Console.WriteLine("Exercício 10 - Ano de Nascimento");
Console.WriteLine("--------------------------------");
Console.WriteLine();

string idade = "";
string anoNascimento = "";

Console.Write("Digite seu ano atual:"); 
idade = Console.ReadLine() ?? "";
int idadeConvertida = int.Parse(idade);


Console.Write("Digite seu ano de nascimento:");
anoNascimento = Console.ReadLine() ?? "";
int anoNascimentoConvertido = int.Parse(anoNascimento);

int resultado = (idadeConvertida - anoNascimentoConvertido);

Console.WriteLine($"Você tem {resultado} anos de idade."); 