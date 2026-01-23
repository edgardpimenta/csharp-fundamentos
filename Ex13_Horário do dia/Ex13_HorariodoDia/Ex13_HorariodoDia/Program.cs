Console.WriteLine("Ex13 Horario do Dia!");
Console.WriteLine("-----------------------");
Console.WriteLine();

string hora = "";

Console.WriteLine("Digite a hora atual (0-23):");
hora = Console.ReadLine() ?? "";
int horaInt = int.Parse(hora);

if (horaInt >= 0 && horaInt <= 11)
{
    Console.WriteLine("Bom dia!");
}
else if (horaInt >= 11 && horaInt <= 17)
{
    Console.WriteLine("Boa tarde!");
}
else if (horaInt >= 18 && horaInt <= 23)
{
    Console.WriteLine("Boa Noite!");
}