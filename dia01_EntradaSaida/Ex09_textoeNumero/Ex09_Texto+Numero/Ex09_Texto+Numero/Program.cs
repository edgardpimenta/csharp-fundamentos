Console.WriteLine("Texto+Numero Formatação");
Console.WriteLine("-----------------------");
Console.WriteLine();

string nome = "";
string idade = "";

Console.Write("Digite seu nome:");
nome = Console.ReadLine() ?? "";

Console.Write("Digite sua idade:");
idade = Console.ReadLine() ?? "";
int idadeNum = int.Parse(idade);

Console.WriteLine($"Seu nome é, {nome} você tem {idadeNum} anos.");
