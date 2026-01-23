using System.Runtime.ConstrainedExecution;

Console.WriteLine("Exercicio 4 Pode votar !");
Console.WriteLine("------------------------");
Console.WriteLine();

string idade = "";

Console.WriteLine("Sistema de Controle de Votação");
Console.WriteLine();

Console.WriteLine("Digite sua idade: ");
idade = Console.ReadLine() ?? "0";
int idadeConvertida = int.Parse(idade);

if (idadeConvertida >= 16)
{
    Console.WriteLine($"Você tem {idade} pode votar !");
}
else
{
    Console.WriteLine($"Você não tem {idade} pode votar !");
}


/// explicação do codigo, criamos um sistema simples que verifica se uma pessoa pode votar ou não com base na idade fornecida pelo usuário.
