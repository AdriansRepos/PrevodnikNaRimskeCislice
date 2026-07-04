using PrevodnikNaRimskeCislice;

while (true)
{
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("=== Převodník římských a arabských čísel ===");
    Console.ResetColor();

    Console.WriteLine("1) Arabské -> Římské");
    Console.WriteLine("2) Římské -> Arabské");
    Console.WriteLine("3) Konec");
    Console.WriteLine();
    Console.Write("Vyber možnost (1/2/3): ");

    char volba = Console.ReadKey().KeyChar;
    Console.WriteLine();
    Console.WriteLine();

    switch (volba)
    {
        case '1':
            PrevéstNaRimske();
            break;

        case '2':
            PrevéstZRimske();
            break;

        case '3':
            return;

        default:
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Neplatná volba.");
            Console.ResetColor();
            break;
    }

    Console.WriteLine();
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.Write("Chceš pokračovat? (A/N): ");
    Console.ResetColor();

    char odpoved = Console.ReadKey().KeyChar;
    Console.WriteLine();

    if (char.ToUpper(odpoved) != 'A')
        break;

    Console.Clear();
}

static void PrevéstNaRimske()
{
    Console.Write("Zadej celé číslo: ");
    int vstup;

    while (!int.TryParse(Console.ReadLine(), out vstup))
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Neplatné zadání, zadej celé číslo.");
        Console.ResetColor();
    }

    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine($"Římská podoba čísla {vstup} je: {Prevody.NaRimske(vstup)}");
    Console.ResetColor();
}

static void PrevéstZRimske()
{
    Console.Write("Zadej římské číslo: ");
    string? vstup = Console.ReadLine()?.ToUpper().Trim();

    if (string.IsNullOrEmpty(vstup))
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Neplatné zadání, zadej římské číslo.");
        Console.ResetColor();
        return;
    }

    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine($"Arabská podoba čísla {vstup} je: {Prevody.ZRimske(vstup)}");
    Console.ResetColor();
}