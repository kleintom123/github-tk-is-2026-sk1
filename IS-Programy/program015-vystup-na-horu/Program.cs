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
    int step = targetHeight / 10;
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
