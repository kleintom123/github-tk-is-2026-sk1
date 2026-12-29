string again = "a";


while(again.ToLower() == "a"){

    Console.Clear();

    Console.WriteLine("*************************************");
    Console.WriteLine("************ Název programu *************");
    Console.WriteLine("*************************************");
    Console.WriteLine("********* # program yay *********");
    Console.WriteLine("*************************************");




    Console.Write("Zadejte číslo (celé číslo): ");
    int aaa;
    while(!int.TryParse(Console.ReadLine(), out aaa))
    {
        Console.Write("Nezadali jste celé číslo. Zadejte číslo znovu: ");
    }


    Console.Write("Zadejte další číslo (celé číslo): ");
    int bbb;
    while(!int.TryParse(Console.ReadLine(), out bbb))
    {
        Console.Write("Nezadali jste celé číslo. Zadejte druhé číslo znovu: ");
    }



    Console.WriteLine();
    Console.WriteLine("====================================");
    Console.WriteLine($"První číslo: {aaa}; Další číslo: {bbb}");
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
