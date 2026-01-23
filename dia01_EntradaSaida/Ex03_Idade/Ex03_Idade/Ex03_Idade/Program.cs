string idade = "";

Console.WriteLine("Digite sua idade:");
idade = Console.ReadLine() ?? "";

Console.Write($"Você tem {idade}, anos de idade.");
Console.ReadKey();