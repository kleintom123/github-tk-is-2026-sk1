string again = "a";

// Řídící cyklus programu
// ToLower() převede vstup na malá písmena, takže program pokračuje při zadání "a" i "A"
// Jakýkoli jiný vstup program ukončí
while(again.ToLower() == "a")
{
    // Vymazání konzole
    Console.Clear();

    //Hlavička programu
    Console.WriteLine("*************************************");
    Console.WriteLine("***** Generátor čísel (10to2) *******");
    Console.WriteLine("*************************************");
    Console.WriteLine("*********** 6. program yay **********");
    Console.WriteLine("*************************************");



    // Počet generovaných čísel (větší než nula)
    Console.Write("Zadejte počet generovaných čísel (přirozené číslo): ");
    int n;
    while(!int.TryParse(Console.ReadLine(), out n) || n <= 0)
    {
        Console.Write("Nezadali jste přirozené číslo. Zadejte počet čísel znovu: ");
    }

    // Načtení dolní meze
    Console.Write("Zadejte dolní mez (celé číslo): ");
    int lowerBound;
    while(!int.TryParse(Console.ReadLine(), out lowerBound))
    {
        Console.Write("Nezadali jste celé číslo. Zadejte dolní mez znovu: ");
    }

    // Načtení horní meze
    Console.Write("Zadejte horní mez (celé číslo větší nebo rovno než dolní mez: ");
    int upperBound;
    while(!int.TryParse(Console.ReadLine(), out upperBound) || upperBound < lowerBound)
    {
        Console.Write("Nezadali jste celé číslo nebo menší než dolní mez. Zadejte horní mez znovu: ");
    }

    // Rekapitulace zadaných hodnot
    Console.WriteLine();
    Console.WriteLine("=======================================================");
    Console.WriteLine($"Počet čísel: {n}; Dolní mez: {lowerBound}; Horní mez: {upperBound}");
    Console.WriteLine("=======================================================");
    Console.WriteLine();

    // Zde budeme pokračovat konkrétním algoritmem

    // Deklarace a alokace pole v paměti
    int[] myRandNumbs = new int[n];

    // Inicializace generátoru náhodných čísel
    Random myRandNumb = new Random();
    //Random myRandNumb = new Random(50); 

    // Generování náhodných čísel a jejich uložení do pole
    Console.WriteLine("Vygenerovaná pseudonáhodná čísla: ");
    for (int i = 0; i < myRandNumbs.Length; i++)
    {
        myRandNumbs[i] = myRandNumb.Next(lowerBound, upperBound + 1);
        Console.Write($"{myRandNumbs[i]}; ");
    }

    // Hledání maxima, minimaa a jejich prvních pozic
    int max = myRandNumbs[0];
    int min = myRandNumbs[0];
    int posMax = 0; // pozice prvního maxima
    int posMin = 0; // potice prního minima

    for( int i = 1; i < n; i++) // i můžeme dát rovný s indexem 1 jelikož bychom porovnávali číslo samo se sebou
    {
        // zjisšťujeme zda i-tý prvek není větší než aktuální hodnota maxima
        if(myRandNumbs[i] > max)
        {
            max = myRandNumbs[i];
            posMax = i;
        }

        // zjisšťujeme zda i-tý prvek není menší než aktuální hodnota minima
        if(myRandNumbs[i] < min)
        {
            min = myRandNumbs[i];
            posMin = i;
        }
    }

    Console.WriteLine();
    Console.WriteLine("====================================");
    Console.WriteLine($"Maximum: {max}");
    Console.WriteLine($"Pozice prvního maxima: {posMax}");
    Console.WriteLine($"Minimum: {min}");
    Console.WriteLine($"Pozice prvního minima: {posMin}");
    Console.WriteLine("====================================");


    // Převod maxima do binární/dvojkové soustavy

    //Ošetření speciálních případů
    if(max == 0)
    {
        Console.WriteLine("Binární zápis maxima: 0");
    }
    else if (max < 0)
    {
        Console.WriteLine("Maximum je záporné číslo - nebudeme řešit.");
    }
    else
    {
        // Pracovní proměnná - abychom si nepřepsali původní hodnotu max
        int tempMax = max;

        // Pole pro uložení jednotlivých zbytků (datový typ int má max 32 bitů, velikost 32 tedy vždy postačí)
        int[] remainders = new int [32];

        // Počítadlo, kolik bitů (zbytků) jsme získali
        int count = 0;

        // cyklus - dělení dvěma, dokud podíl neklesne na 0
        while(tempMax > 0)
        {
            // Zbytek po dělení 2 (vždy vyjde 0 nebo 1)
            remainders[count] = tempMax % 2;

            // Celočíselné dělení dvěma (posun na další řád)
            tempMax = tempMax / 2;

            // Zvedání počtu nalezených zbytků
            count++;
        }

        Console.Write($"Binární zápis maxima ({max}): ");
        // Výpis zbytků v opačném pořadí (od posledního zbytku k prvnímu)
        for (int i = count - 1; i >= 0; i--)
        {
            Console.Write(remainders[i]);
        }
        Console.WriteLine();

    }





    // Dotaz směrem k uživateli na opakování
    Console.WriteLine();
    Console.Write("Pro opakování programu stiskněte klávesu a. Následně potvrďte klaváseou Enter ");
    Console.WriteLine("Jakoukoliv jinou klávesou program ukončíte");
    Console.WriteLine();
    Console.WriteLine();
    Console.Write("Chcete program pustit znovu?  ");
    again = Console.ReadLine() ?? "";
}
