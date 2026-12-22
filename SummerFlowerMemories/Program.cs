using System;
using System.Collections.Generic;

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
                    StartGameplay();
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

        int promptTop = Console.CursorTop;

        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.Write("        * Press ENTER to continue *");
        Console.ResetColor();

        while (Console.ReadKey(true).Key != ConsoleKey.Enter)
        {
        }

        // Hapus prompt setelah ENTER ditekan
        Console.SetCursorPosition(0, promptTop);
        Console.Write(new string(' ', Console.WindowWidth - 1));

        Console.SetCursorPosition(0, promptTop);
    }

    static void ShowScene(string sceneTitle, string[] lines)
    {
        // Bersihkan layar ketika memasuki scene baru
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
        Console.Clear();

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
    }

    static void StartGameplay()
    {
        StartSculptPuzzle();
        ShowPrologueEnding();
    }


    static void ShowSculptMenu(int currentPart, List<string> selectedShapes)
    {
        Console.Clear();

        Console.WriteLine("+--------------------------------------------------+");
        Console.WriteLine("|                  WATER SCULPTURE                 |");
        Console.WriteLine("+--------------------------------------------------+");
        Console.WriteLine();

        Console.WriteLine("FORM THE WATER BIRD");
        Console.WriteLine();

        ShowSculptureSlots(selectedShapes);

        Console.WriteLine("Part " + currentPart + " of 3");
        Console.WriteLine();

        Console.WriteLine("Choose a shape:");
        Console.WriteLine("1. ○ Lingkaran");
        Console.WriteLine("2. △ Segitiga");
        Console.WriteLine("3. □ Kotak");

        Console.WriteLine();
        Console.Write("Input: ");
    }

    static string GetShapeSymbol(string shape)
    {
        switch (shape)
        {
            case "Lingkaran":
                return "○";

            case "Segitiga":
                return "△";

            case "Kotak":
                return "□";

            default:
                return "-";
        }
    }

    static void ShowSculptureSlots(List<string> selectedShapes)
    {
        Console.WriteLine("YOUR SCULPTURE");
        Console.WriteLine();

        for (int i = 0; i < 3; i++)
        {
            string symbol = "-";

            if (i < selectedShapes.Count)
            {
                symbol = GetShapeSymbol(selectedShapes[i]);
            }

            Console.Write("[ Part " + (i + 1) + ": " + symbol + " ] ");
        }

        Console.WriteLine();
        Console.WriteLine();

        Console.WriteLine("Progress: " + selectedShapes.Count + " / 3");

        if (selectedShapes.Count > 0)
        {
            string latestShape = selectedShapes[selectedShapes.Count - 1];

            Console.WriteLine(
                "Pilihan terakhir: " +
                GetShapeSymbol(latestShape) + " " + latestShape
            );
        }

        Console.WriteLine();
    }
    static int ReadShapeChoice()
    {
        while (true)
        {
            string input = Console.ReadLine() ?? "";

            if (int.TryParse(input, out int choice))
            {
                if (choice >= 1 && choice <= 3)
                {
                    return choice;
                }
            }

            Console.WriteLine("Input tidak valid. Pilih angka 1 sampai 3.");
            Console.Write("Input: ");
        }
    }

    static List<string> SelectThreeShapes()
    {
        List<string> selectedShapes = new List<string>();

        for (int currentPart = 1; currentPart <= 3; currentPart++)
        {
            ShowSculptMenu(currentPart, selectedShapes);

            int choice = ReadShapeChoice();

            string selectedShape = "";

            switch (choice)
            {
                case 1:
                    selectedShape = "Lingkaran";
                    break;

                case 2:
                    selectedShape = "Segitiga";
                    break;

                case 3:
                    selectedShape = "Kotak";
                    break;
            }

            selectedShapes.Add(selectedShape);
        }

        return selectedShapes;
    }

    static bool IsCorrectSculpture(List<string> selectedShapes)
    {
        int circleCount = 0;
        int triangleCount = 0;

        foreach (string shape in selectedShapes)
        {
            if (shape == "Lingkaran")
            {
                circleCount++;
            }
            else if (shape == "Segitiga")
            {
                triangleCount++;
            }
        }

        return selectedShapes.Count == 3
            && circleCount == 1
            && triangleCount == 2;
    }

    static void ShowWrongAnswer()
    {
        Console.Clear();

        Console.WriteLine("+--------------------------------------------------+");
        Console.WriteLine("|                  WATER SCULPTURE                 |");
        Console.WriteLine("+--------------------------------------------------+");
        Console.WriteLine();

        Console.WriteLine("PEMUDA");
        Console.WriteLine();

        Console.WriteLine(
            "\"Hmm sepertinya agak keliru... tak apa cobalah lagi, " +
            "dan ingat 3 bagian yaitu 1 bulat dan 2 segitiga.\""
        );

        Console.WriteLine();
        Console.WriteLine("Press ENTER to try again...");
        Console.ReadLine();
    }

    static void StartSculptPuzzle()
    {
        bool puzzleCompleted = false;

        while (!puzzleCompleted)
        {
            List<string> selectedShapes = SelectThreeShapes();

            Console.Clear();

            Console.WriteLine("+--------------------------------------------------+");
            Console.WriteLine("|                  WATER SCULPTURE                 |");
            Console.WriteLine("+--------------------------------------------------+");
            Console.WriteLine();

            ShowSculptureSlots(selectedShapes);

            if (IsCorrectSculpture(selectedShapes))
            {
                puzzleCompleted = true;

                Console.WriteLine("The sculpture is taking shape!");
                Console.WriteLine();
                Console.WriteLine("Press ENTER to continue...");
                Console.ReadLine();
            }
            else
            {
                ShowWrongAnswer();
            }
        }

        PlaySuccessScene();
    }

    static void PlaySuccessScene()
    {
        string[] successScene =
        {
        "*Air mulai membentuk seekor burung di atas telapak tangan salah satu anak.*",
        "*Anak tersebut ternganga melihat burung yang bertengger di tangannya.*",
        "*Anak lainnya juga ingin mencoba.*",
        "*Setelah berhasil, mereka berdua melompat-lompat kegirangan.*",
        "Anak-anak: \"Hebat! Hebat! Apa ini? Hebat sekali!\"",
        "*Burung tersebut terbang dan berubah menjadi embun, sama seperti sebelumnya.*",
        "*Kedua anak melihat sang pemuda.*",
        "Anak-anak: \"Kak, yang tadi itu apa?!\"",
        "Pemuda: \"Hmm, kalau dari tempat asalku sendiri ini adalah seni daerah untuk mengukir air, tapi untuk kalian mungkin akan lebih mudah untuk menyebutnya sihir.\"",
        "*Dia tersenyum lembut saat mengatakan itu.*",
        "*Kami berdua ternganga atas apa yang pemuda itu katakan.*",
        "\"Sihir...\"",
        "*Mata kami mulai berbinar.*"
    };

        Console.Clear();
        ShowScene("SCENE 06 - THE FIRST CREATION", successScene);
    }

    static void ShowPrologueEnding()
    {
        ShowNarration(
            "Ini adalah kisah tentang musim panas, sang bunga, dan dua memori anak kecil yang tidak akan pernah kami lupakan."
        );

        Console.Clear();

        Console.WriteLine("+--------------------------------------------------+");
        Console.WriteLine("|                                                  |");
        Console.WriteLine("|      SUMMER, FLOWER AND TWO CHILDREN MEMORIES    |");
        Console.WriteLine("|                                                  |");
        Console.WriteLine("+--------------------------------------------------+");

        Console.WriteLine();
        Console.WriteLine("END OF PROLOG");
        Console.WriteLine();
        Console.WriteLine("Press ENTER to return to Main Menu...");
        Console.ReadLine();
    }
}