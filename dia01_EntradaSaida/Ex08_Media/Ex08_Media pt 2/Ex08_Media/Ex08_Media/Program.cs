Console.WriteLine("Calculadora simples de Média");
Console.WriteLine("----------------------------");
Console.WriteLine();

string num1 = "";
string num2 = "";

Console.Write("Digite um número:");
num1 = Console.ReadLine() ?? "";
int numero1 = int.Parse(num1);

Console.Write("Digite outro número:");
num2 = Console.ReadLine() ?? "";
int numero2 = int.Parse(num2);

int resultado = (numero1 + numero2) / 2;

Console.WriteLine();
Console.WriteLine($"A média entre {numero1} e {numero2} é = {resultado}");