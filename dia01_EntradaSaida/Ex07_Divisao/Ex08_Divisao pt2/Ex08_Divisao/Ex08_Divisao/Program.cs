Console.WriteLine("Calculadora de Divisão Simples");
Console.WriteLine("-----------------------------------------");

Console.WriteLine(); // Espaço para melhor visualização

string num1 = ""; // Declaração das variáveis
string num2 = "";

Console.WriteLine("Digite um número:");
num1 = Console.ReadLine() ?? "";
int numero1 = int.Parse(num1);


Console.WriteLine("Digite outro numero:");
num2 = Console.ReadLine() ?? "";
int numero2 = int.Parse(num2);

int resultado = numero1 / numero2;

Console.WriteLine($"O resultado da divisão do número {numero1} dividido por {numero2} = {resultado}");

Console.ReadKey();


