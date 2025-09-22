Console.Clear();
Console.WriteLine("Por favor, digite uma frase:");
string fraseOriginal = Console.ReadLine();
string fraseCebolinha = fraseOriginal.Replace("r", "L").Replace("R", "L");
Console.BackgroundColor = ConsoleColor.Green;
Console.WriteLine($"\nO Cebolinha diz: {fraseCebolinha}");
Console.ResetColor();