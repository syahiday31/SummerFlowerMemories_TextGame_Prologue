using System;

class Program
{
    static void Main()
    {
        bool isRunning = true;

        while (isRunning)
        {
            Console.Clear();
            ShowMainMenu();

            Console.Write("Pilih: ");
            string input = Console.ReadLine() ?? "";

            bool validNumber = int.TryParse(input, out int choice);

            if (!validNumber)
            {
                Console.WriteLine("Masukkan angka yang valid!");
                Console.ReadKey(true);
                continue;
            }

            switch (choice)
            {
                case 1:
                    Console.Clear();

                    ShowNarration("Musim panas adalah musim yang banyak ditunggu oleh banyak anak-anak.");
                    ShowNarration("Kenapa kamu bilang?");
                    ShowNarration("Tentu saja karena liburan musim panas.");

                    break;

                case 2:
                    isRunning = false;
                    break;

                default:
                    Console.WriteLine("Piliha tidak tersedia.");
                    Console.ReadKey(true);
                    break;
            }
        }

        Console.Clear();
        Console.WriteLine("Terima kasih sudah bermain!");
    }

    static void ShowMainMenu()
    {
        Console.WriteLine("+--------------------------------------------------+");
        Console.WriteLine("|      SUMMER, FLOWER AND TWO CHILDREN MEMORIES    |");
        Console.WriteLine("+--------------------------------------------------+");
        Console.WriteLine();
        Console.WriteLine("1. Start");
        Console.WriteLine("2. Quit");
    }

    static void ShowNarration(string text)
    {
        Console.WriteLine(text);
        Console.WriteLine();
        Console.WriteLine("Press ENTER to continue...");
        Console.ReadLine();
    }
}