string nome = "";
string idade = "";
string anoNascimento = "";


Console.WriteLine("Digite seu nome:");
nome = Console.ReadLine() ?? "";

Console.WriteLine("Digite sua idade:");
idade = Console.ReadLine() ?? ""; // Lê a idade como string
int idadeInt = int.Parse(idade); // Converte a string idade para um inteiro

Console.WriteLine("Digite seu ano de nascimento:");
anoNascimento = Console.ReadLine() ?? ""; // Lê o ano de nascimento como string
int anoNascimentoInt = int.Parse(anoNascimento); // Converte a string anoNascimento para um inteiro

int resultado = 2026 - anoNascimentoInt;

Console.WriteLine ($"Olá {nome}, em 2026 você terá {resultado} anos.");