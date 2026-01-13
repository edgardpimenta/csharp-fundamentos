string nome = "";
Console.WriteLine("Digite seu nome:");
nome = Console.ReadLine() ?? "";

Console.Write($"Olá {nome}, seja muito bem vindo(a)!");
Console.ReadKey(); 