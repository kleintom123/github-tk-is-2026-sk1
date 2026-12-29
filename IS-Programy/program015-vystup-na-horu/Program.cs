string again = "a";

// Max výška hory
const int maxHeight = 8849;


while(again.ToLower() == "a"){

    Console.Clear();
    Console.WriteLine("==========================================");
    Console.WriteLine("       SIMULACE VÝSTUPU NA HORU");
    Console.WriteLine("==========================================");
    Console.WriteLine();


    // Načtení startovní výšky
    Console.Write($"Zadejte startovní výšku (0 - {maxHeight - 1} m): ");
    int startHeight;
    while (!int.TryParse(Console.ReadLine(), out startHeight) || startHeight < 0 || startHeight >= maxHeight)
    {
        Console.Write($"Nezadali jste platnou výšku. Zadejte celé číslo od 0 do {maxHeight - 1}: ");
    }

    // Načtení cílové výšky
    Console.Write($"Zadejte cílovou výšku (0 - {maxHeight} m): ");
    int targetHeight;
    while (!int.TryParse(Console.ReadLine(), out targetHeight) || targetHeight <= startHeight || targetHeight > maxHeight)
    {
        Console.Write($"Nezadali jste platnou výšku. Zadejte celé číslo od 0 do {maxHeight}: ");
    }

    // Výpočet vrstevnice (step) s převýšením
    int elevationGain = targetHeight - startHeight;

    int step = elevationGain / 20;
    if (step == 0)
    {
        step = 1;
    }


    // Výpočet vzdálenosti po svahu (Pythagorova věta)
    double heightKm = elevationGain / 1000.0;
    double horizontalDistanceKm = heightKm * 3.0;
    double slopeDistanceKm = Math.Sqrt(Math.Pow(horizontalDistanceKm, 2) + Math.Pow(heightKm, 2));
    
    // Výběr profilu trasy
    Console.WriteLine();
    Console.WriteLine("Vyberte profil terénu / tempo:");
    Console.WriteLine("1 - Pohodová turistika (4,0 km/h | 400 výškových m/h)");
    Console.WriteLine("2 - Svižný výstup      (5,0 km/h | 550 výškových m/h)");
    Console.WriteLine("3 - Náročný terén      (3,5 km/h | 350 výškových m/h)");
    Console.WriteLine("Vaše volba (1-3): ");

    int difficulty;
    while (!int.TryParse(Console.ReadLine(), out difficulty) || difficulty < 1 || difficulty > 3)
    {
        Console.Write("Neplatná volba. Zadejte číslo 1, 2 nebo 3: ");
    }

    double avgSpeedKmH = 5.0;
    double avgClimbMH = 550.0;
    string difficultyName = "Svižný výstup";

    switch (difficulty)
    {
        case 1:
            avgSpeedKmH = 4.0;
            avgClimbMH = 400.0;
            difficultyName = "Pohodová turistika";
            break;
        case 2:
            avgSpeedKmH = 5.0;
            avgClimbMH = 550.0;
            difficultyName = "Svižný výstup";
            break;
        case 3:
            avgSpeedKmH = 3.5;
            avgClimbMH = 350.0;
            difficultyName = "Náročný terén";
            break;        
    }


    // Výpočet času 
    double timeHours = (slopeDistanceKm / avgSpeedKmH) + (elevationGain / avgClimbMH);
    TimeSpan duration = TimeSpan.FromHours(timeHours);

    // Vytvoření a naplnění pole vrstevnic
    int levelCount = (elevationGain / step) + 1;
    int [] contours = new int[levelCount];

    for (int i = 0; i < levelCount; i++)
    {
        contours[i] = startHeight + (i * step);
    }

    // Poslední prvek (vrchol) bude vždy targetHeight
    contours[levelCount - 1] = targetHeight;

    // Vytvoření a plnění pole zoneLabels
    string[] zoneLabels = new string[levelCount];

    for (int i = 0; i < levelCount; i++)
    {
        int h = contours[i];

        if(h == 0)
            zoneLabels[i] = "Údolí";
        else if (h <= 800)
            zoneLabels[i] = "Podhůří (listnatý les)";
        else if (h <= 1400)
            zoneLabels[i] = "Horský les (smrčiny)";
        else if (h <= 1900)
            zoneLabels[i] = "Kosodřevina";
        else if (h <= 2600)
            zoneLabels[i] = "Alpinské louky a sutě";
        else if (h <= 3500)
            zoneLabels[i] = "Vysokohorské skály";
        else
            zoneLabels[i] = "Věčný sníh a ledovce";    
    }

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

    // Mezery zleva 
    for (int s = 0; s < i; s++)
    {
        Console.Write(" ");
    }

    // Vykreslení hvězdiček s animací
    Console.ForegroundColor = (i == levelCount - 1) ? ConsoleColor.Yellow : ConsoleColor.DarkGreen;
    int starCount = rowFromTop + 1;

    for (int j = 1; j <= starCount; j++)
    {
        Console.Write("* ");
        System.Threading.Thread.Sleep(System.TimeSpan.FromMilliseconds(20));
    }

    // Zarovnání a výpis zón
    int maxStarsWidth = levelCount * 2;
    int currentLineWidth = i + (starCount * 2);
    int paddindRight = maxStarsWidth - currentLineWidth;
    if (paddindRight < 0) paddindRight = 0;

    Console.Write(new string(' ', paddindRight));
    Console.ForegroundColor = (i == levelCount - 1) ? ConsoleColor.Yellow : ConsoleColor.Cyan;

   if (i == levelCount - 1)
    {
        Console.Write($"  <-- VRCHOL ({targetHeight} m) | {zoneLabels[i]}");           
    }
    else
    {
    Console.Write($"  | {zoneLabels[i]}");        
    }

    Console.ResetColor();
    Console.WriteLine();
    }

    // Výpis statistik
    Console.WriteLine();
    Console.WriteLine("====================================================");
    Console.WriteLine($"Cílová výška: {targetHeight} m | Krok vrstevnice: {step} m");
    Console.WriteLine($"Ušlá vzdálenost: {slopeDistanceKm:F2} km");
    Console.WriteLine($"Odhadovaný čas: {(int)duration.TotalHours} hod {duration.Minutes} min");
    Console.WriteLine($"Profil terénu: {difficultyName}");
    Console.WriteLine("====================================================");
    Console.WriteLine();

    


    Console.WriteLine();
    Console.Write("Pro opakování programu stiskněte klávesu a. Následně potvrďte klaváseou Enter ");
    Console.WriteLine("Jakoukoliv jinou klávesou program ukončíte");
    Console.WriteLine();
    Console.WriteLine();
    Console.Write("Chcete program pustit znovu?  ");
    again = Console.ReadLine() ?? "";
}
