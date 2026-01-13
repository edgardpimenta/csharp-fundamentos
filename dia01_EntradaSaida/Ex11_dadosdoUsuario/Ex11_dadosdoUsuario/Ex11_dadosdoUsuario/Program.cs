using static System.Runtime.InteropServices.JavaScript.JSType;

Console.WriteLine("Exércicio Dados do Usuario");
Console.WriteLine("--------------------------");
Console.WriteLine();

///Nome + ano nascimento + idade.

string nome = "";
string anoNascimento = "";
string idade = "";

Console.Write("Digite seu nome:");
nome = Console.ReadLine() ?? "";

Console.Write("Digite seu ano de nascimento:");
anoNascimento = Console.ReadLine() ?? "";
int anoNasc = int.Parse(anoNascimento);


Console.Write("Digite sua idade (obs: use o ano atual que você está):");
idade = Console.ReadLine() ?? "";
int idadeInt = int.Parse(idade);

int resultado = (idadeInt - anoNasc);

Console.WriteLine($"Seu nome é {nome} você tem {resultado} anos de idade.");



