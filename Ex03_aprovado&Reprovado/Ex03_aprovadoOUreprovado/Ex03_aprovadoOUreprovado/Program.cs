Console.WriteLine("Exercicio 3 Aprovado ou Reprovado!");
Console.WriteLine("----------------------------------");
Console.WriteLine();

string nota = "";
string aluno = "";

Console.WriteLine("Sistema de Aptidão Escolar, Necessario nota minima 7 para aprovação.");
Console.WriteLine(); // Linha em branco para melhor visualização

Console.Write("Digite o nome do aluno:");
aluno = Console.ReadLine() ?? "Aluno Desconhecido";

Console.Write("Digite a nota do aluno:");
nota = Console.ReadLine() ?? "0";
double notaConvertida = double.Parse(nota); // Convertendo a string para double

if (notaConvertida >= 7)
{
    Console.WriteLine($"Parabéns {aluno} Você foi aprovado com {notaConvertida:F2}!");
}
else
{
    Console.WriteLine($"Infelizmente você foi reprovado {aluno} , sua nota foi {notaConvertida:F2} Boa sorte na proxima vez!");
}

Console.ReadKey();


// Explicação do Exercicio 3 (utilizando estrutura de controle de fluxo if else)

/// //explicacao da linha de codigo, primeiro criei duas strings uma nota e outra aluno para armazenar os valores digitados pelos usuarios 
/// depois defini a parte nota como string para que o readline possa ler por que ele so aceita string ou null, entao defini primeiro como string para depois definilo como double
/// como pode ver no cosdigo criei a variavel notaConvertida para converter a nota que era uma string para um double um numero para que quando formos fazer a operacao de comparacao if else 
/// podessemos usar os operadores logicos de comparacao como maior igual  e etc.. entao fiz a comparacao se a notaConvertida for maior ou igual a 7

