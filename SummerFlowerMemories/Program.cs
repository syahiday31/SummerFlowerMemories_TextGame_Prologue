using System;

class program
{
    static void Main()
    {
        Console.WriteLine("+--------------------------------------------------+");
        Console.WriteLine("|                                                  |");
        Console.WriteLine("|      SUMMER, FLOWER AND TWO CHILDREN MEMORIES    |");
        Console.WriteLine("|                                                  |");
        Console.WriteLine("+--------------------------------------------------+");

        Console.WriteLine();
        Console.WriteLine("MAIN MENU");
        Console.WriteLine();
        Console.WriteLine("1. Start");
        Console.WriteLine("2. Quit");
        Console.WriteLine();

        Console.Write("Pilih: ");

        string choice = Console.ReadLine() ?? "";

        if (choice == "1")
        {
            Console.WriteLine("Game dimulai!");
        }
        else if (choice == "2")
        {
            Console.WriteLine("Terima kasih sudah bermain.");
        }
        else
        {
            Console.WriteLine("Pilihan tidak valid.");
        }
    }
}