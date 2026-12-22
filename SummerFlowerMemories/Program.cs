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
                    PlayPrologue();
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

    static void ShowScene(string sceneTitle, string[] lines)
    {
        Console.Clear();

        Console.WriteLine("+--------------------------------------------------+");
        Console.WriteLine("| " + sceneTitle);
        Console.WriteLine("+--------------------------------------------------+");
        Console.WriteLine();

        foreach (string line in lines)
        {
            ShowNarration(line);
        }
    }

    static void PlayPrologue()
    {
        string[] opening =
        {
        "Musim panas.",
        "Musim panas adalah musim yang banyak ditunggu oleh banyak anak-anak.",
        "Kenapa kamu bilang?",
        "Tentu saja karena liburan musim panas.",
        "Aku sendiri sangat menyukai liburan musim panas.",
        "Begitu pun dengan sahabatku.",
        "Namun dari semua liburan musim panas itu,",
        "ada satu liburan musim panas kami yang tidak akan pernah kami lupakan,",
        "sampai kapanpun itu..."
    };

        ShowScene("PROLOG - MUSIM PANAS", opening);

        string[] runningChildren =
        {
        "*Scene berpindah. Terlihat dua anak berlari melewati pepohonan dan sungai kecil.*",
        "Anak 1: \"Cepat!\" *tertawa*",
        "Anak 2: \"Panas sekali!\" *tertawa*"
    };

        ShowScene("SCENE 01 - SUMMER RUN", runningChildren);

        string[] waterfall =
        {
        "*Dua anak itu sampai di air terjun, tetapi mereka langsung bersembunyi di balik pepohonan.*",     
        "*Di air terjun terlihat seorang pemuda berusia sekitar dua puluh tahun sedang mengobok-obok air.*",    
        "*Tak lama kemudian, sesuatu terlihat bertengger di tangannya. Sebuah burung.*",    
        "*Namun burung itu terbuat dari air.*",   
        "*Pria tersebut mengayunkan tangannya ke atas. Burung itu terbang, tetapi badannya berubah kembali menjadi air dan menjadi embun-embun.*",  
        "*Embun tersebut dilewati sinar matahari yang membuat sedikit pelangi.*"
    };

        ShowScene("SCENE 02 - THE WATERFALL", waterfall);

        string[] noticed =
        {
        "*Di saat mereka berdua ternganga, pria tersebut melihat ke arah mereka.*",   
        "*Keduanya langsung bersembunyi di balik semak-semak.*", 
        "*Alih-alih meneriaki mereka, sang pria justru tersenyum.*",
        "Pemuda: \"Tak perlu bersembunyi! Kemarilah!\""
    };

        ShowScene("SCENE 03 - DISCOVERED", noticed);

        string[] conversation =
        {
        "*Dua anak tersebut keluar dari semak-semak dan mendekat dengan agak malu.*",
        "Anak-anak: \"Kami minta maaf karena sudah diam-diam memperhatikan.\"",
        "Pemuda: \"Tak apa. Lagi pula aku tidak berniat menyembunyikan apa pun sama sekali.\"",
        "*Salah satu anak menunjuk ke arah embun-embun yang berjatuhan.*",
        "Anak 1: \"Tadi... itu apa?\"",
        "*Sang pemuda tersenyum kembali.*",
        "Pemuda: \"Kalian mau coba?\"",
        "Anak-anak: \"Ehh??\"",
        "Anak 1: \"Boleh? Apakah boleh?\""
    };

        ShowScene("SCENE 04 - THE INVITATION", conversation);

        string[] instruction =
        {
        "*Pria tersebut menenggelamkan tangannya ke dalam air.*",
        "Pemuda: \"Pertama-tama cobalah untuk berpikir bahwa air seperti sebuah tanah liat dan kita bisa membentuknya.\"",
        "Pemuda: \"Bagaimana jika tiga bagian dahulu, satu bulatan untuk badan dan dua segitiga untuk sayap? Itu untuk permulaan.\"",
        "*Salah satu anak mulai membentuk air sesuai arahan pemuda tersebut.*"
    };

        ShowScene("SCENE 05 - LEARNING THE ART", instruction);

        Console.Clear();

        ShowNarration(
            "Ini adalah kisah tentang musim panas, sang bunga, dan dua memori anak kecil yang tidak akan pernah kami lupakan."
        );

        Console.Clear();

        Console.WriteLine("+--------------------------------------------------+");
        Console.WriteLine("|                                                  |");
        Console.WriteLine("|      SUMMER, FLOWER AND TWO CHILDREN MEMORIES    |");
        Console.WriteLine("|                                                  |");
        Console.WriteLine("+--------------------------------------------------+");

        ShowNarration("END OF PROLOG");
    }
}