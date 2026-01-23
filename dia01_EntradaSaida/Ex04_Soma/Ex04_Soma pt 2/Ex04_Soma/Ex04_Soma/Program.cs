Console.WriteLine("****CALCULADORA DE SOMA SIMPLES****\n");

string num1 = "";
string num2 = "";

Console.WriteLine("Digite o primeiro número:");
num1 = Console.ReadLine() ?? ""; // Lê a entrada do usuário como uma string
int numero1 = int.Parse(num1); // Converte a string lida para um número inteiro

Console.WriteLine("Digite o segundo numero:");
num2 = Console.ReadLine() ?? ""; // Lê a entrada do usuário como uma string
int numero2 = int.Parse(num2); // Converte a string lida para um número inteiro

int soma = numero1 + numero2; // Realiza a soma dos dois números inteiros

Console.WriteLine("O resultado da soma é: " + soma); // Exibe o resultado da soma
