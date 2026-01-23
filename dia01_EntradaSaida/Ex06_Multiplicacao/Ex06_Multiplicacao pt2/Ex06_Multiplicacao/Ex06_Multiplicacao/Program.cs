Console.WriteLine("*****Calculadora de Multiplicacao Simples******"); 

string num1 = "";
string num2 = "";

Console.WriteLine("Digite o primeiro número:");
num1 = Console.ReadLine() ?? "";
int numero1 = int.Parse(num1);


Console.WriteLine("Digite o segundo número:");
num2 = Console.ReadLine() ?? "";
int numero2 = int.Parse(num2);

int resultado = numero1 * numero2;

Console.WriteLine($"Resultado da multiplicação de {numero1} x {numero2} \nÉ igual a: {resultado}");
