// ZADANIE #1

using System;
using System.Security.Claims;

namespace Zadanie
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("Podaj słowo:");
            
            string slowo = Console.ReadLine();

            Console.WriteLine(slowo.ToUpper());
            Console.WriteLine(slowo.ToLower());
            Console.WriteLine(slowo.Substring(1));
        }
    }
}

//using System;

//Console.WriteLine("Wpisz zdanie:");
//string t = Console.ReadLine().Trim();

//Console.WriteLine(t.Length);
//Console.WriteLine(t.ToUpper());
//Console.WriteLine(t.ToLower());

//Console.WriteLine("Wybierz: 1-Wielkie, 2-Małe, 3-Capitalize");
//string w = Console.ReadLine();

// zadanie #1.1
// zadanie #1.2
//string r = w == "1" ? t.ToUpper() :
//           w == "2" ? t.ToLower() :
//           w == "3" ? t.Substring(0, 1).ToUpper() + t.Substring(1).ToLower() : "Błąd";

//Console.WriteLine(r);



// ZADANIE #2

//using System;

//namespace Zadanie
//{
//    class Program
//    {
//        static void Main()
//        {
//            Console.WriteLine("Wpisz tekst:");
//            string t = Console.ReadLine().Trim();

//            // Pobieramy pierwszą literę (od indeksu 0, weź 1 znak)
//            string pierwsza = t.Substring(0, 1);

//            // Pobieramy ostatnią literę
//            // t.Length - 1 to pozycja ostatniego znaku
//            string ostatnia = t.Substring(t.Length - 1, 1);

//            Console.WriteLine($"Tekst: {t}");
//            Console.WriteLine($"Długość: {t.Length}");
//            Console.WriteLine($"Pierwsza: {pierwsza}");
//            Console.WriteLine($"Ostatnia: {ostatnia}");

//            Console.ReadKey();
//        }
//    }
//}



// ZADANIE #3

//using System;

//namespace Zadanie
//{
//    class Program
//    {
//        static void Main()
//        {
//            Console.WriteLine("Wpisz tekst:");
//            string t = Console.ReadLine();

//            Console.WriteLine("Jaki znak chcesz wyszukać?");
//            char szukany = Console.ReadKey().KeyChar;
//            Console.WriteLine();

//            int licznik = 0;

//            foreach (char znak in t)
//            {
//                if (znak == szukany)
//                {
//                    licznik++;
//                }
//            }

//            Console.WriteLine($"Litera '{szukany}' występuje {licznik} razy");
//            Console.ReadKey();
//        }
//    }
//}

// zadanie 3



// ZADANIE #4

//using System;

//namespace Zadanie
//{
//    class Program
//    {
//        static void Main()
//        {
//            // 1. Prosimy użytkownika o wpisanie tekstu
//            Console.WriteLine("Wpisz zdanie:");
//            string t = Console.ReadLine();

//            // 2. Tworzymy nową zmienną, w której spacje są zamienione na "_"
//            string wynik = t.Replace(" ", "_");

//            // 3. Wyświetlamy wynik
//            Console.WriteLine("Tekst po zamianie:");
//            Console.WriteLine(wynik);

//            // 4. Zatrzymujemy konsolę, żeby wynik nie zniknął
//            Console.WriteLine("\nNaciśnij dowolny klawisz, aby wyjść...");
//            Console.ReadKey();
//        }
//    }
//}


