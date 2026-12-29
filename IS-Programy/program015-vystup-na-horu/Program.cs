string again = "a";

// Max výška hory
const int maxHeight = 8849;


while(again.ToLower() == "a"){

    Console.Clear();
    Console.WriteLine("==========================================");
    Console.WriteLine("       SIMULACE VÝSTUPU NA HORU");
    Console.WriteLine("==========================================");
    Console.WriteLine();



    // Načtení cílové výšky
    Console.Write($"Zadejte cílovou výšku (0 - {maxHeight} m): ");
    int targetHeight;
    while (!int.TryParse(Console.ReadLine(), out targetHeight) || targetHeight < 0 || targetHeight > maxHeight)
    {
        Console.Write($"Nezadali jste platnou výšku. Zadejte celé číslo od 0 do {maxHeight}: ");
    }

    // Výpočet vrstevnice (step) z cílové výšky (targetHeight)
    int step = targetHeight / 20;
    if (step == 0)
    {
        step = 1;
    }

    // Průměrná rychlost (v MVP pevná)
    double avgSpeedKmH = 4.0;
    double avgClimbMH = 400.0;

    // Výpočet vzdálenosti po svahu (Pythagorova věta)
    double heightKm = targetHeight / 1000.0;
    double horizontalDistanceKm = heightKm * 3.0;
    double slopeDistanceKm = Math.Sqrt(Math.Pow(horizontalDistanceKm, 2) + Math.Pow(heightKm, 2));
    
    // Výpočet času 
    double timeHours = (slopeDistanceKm / avgSpeedKmH) + (targetHeight / avgClimbMH);
    TimeSpan duration = TimeSpan.FromHours(timeHours);

    // Vytvoření a naplnění pole vrstevnic
    int levelCount = (targetHeight / step) + 1;
    int [] contours = new int[levelCount];

    for (int i = 0; i < levelCount; i++)
    {
        contours[i] = i * step;
    }

    // Poslední prvek (vrchol) bude vždy targetHeight
    contours[levelCount - 1] = targetHeight;

    // Vykreslení hory

    Console.WriteLine();
    Console.WriteLine("--- VIZUALIZACE HORY ---");
    Console.WriteLine();

    for (int i = levelCount - 1; i >= 0; i--)
    {
        int currentHeight = contours[i];
        int rowFromTop = (levelCount - 1) - i;

    // Výška vlevo 
    Console.ForegroundColor = ConsoleColor.Gray;
    Console.Write($"{currentHeight,4} m | ");

    // Vnitřní cyklus 1: mezery zleva 
    for (int s = 0; s < i; s++)
    {
        Console.Write(" ");
    }

    // Vnitřní cyklus 2: vykreslení hvězdiček s animací
    Console.ForegroundColor = (i == levelCount - 1) ? ConsoleColor.Yellow : ConsoleColor.DarkGreen;
    int starCount = rowFromTop + 1;

    for (int j = 1; j <= starCount; j++)
    {
        Console.Write("* ");
        System.Threading.Thread.Sleep(System.TimeSpan.FromMilliseconds(20));
    }

    // Označení vrcholu
    if (i == levelCount - 1)
    {
        Console.Write($" <-- VRCHOL ({targetHeight} m)");
    }

    Console.ResetColor();
    Console.WriteLine();
    }

    // Výpis statistik
    Console.WriteLine();
    Console.WriteLine("====================================");
    Console.WriteLine($"Cílová výška: {targetHeight} m | Krok vrstevnice: {step} m");
    Console.WriteLine($"Ušlá vzdálenost: {slopeDistanceKm:F2} km");
    Console.WriteLine($"Odhadovaný čas: {(int)duration.TotalHours} hod {duration.Minutes} min");
    Console.WriteLine("====================================");
    Console.WriteLine();

    // Zde budeme pokračovat konkrétním algoritmem
    


    Console.WriteLine();
    Console.Write("Pro opakování programu stiskněte klávesu a. Následně potvrďte klaváseou Enter ");
    Console.WriteLine("Jakoukoliv jinou klávesou program ukončíte");
    Console.WriteLine();
    Console.WriteLine();
    Console.Write("Chcete program pustit znovu?  ");
    again = Console.ReadLine() ?? "";
}
