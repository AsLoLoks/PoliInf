using System.Diagnostics.Contracts;
using static System.Net.WebRequestMethods;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace PoliInf.ExercisesArrays
{
    public class ArrayExercises
    {
        // Zad 1 ----------------------------------------------------------------------------------------------------------
        //  Napisz program, który w 10-elementowej tablicy jednowymiarowej o nazwie dane
        //  umieszcza liczby z przedziału od 0 do 9.
        public static void OneDimensionalArrayTenElements()
        {
            int[] array = new int[10];
            Console.WriteLine(" Program wyswietla zawartosc tablicy jednowymiarowej 10 elementowej: ");

            for ( int i = 0; i < array.Length; i++ )
            {
                array[i] = i;
                Console.WriteLine($"Dane [{i}] = " + array[i]);
            }
        }
        // Zad 2 ----------------------------------------------------------------------------------------------------------
        //  Napisz program, który w zadeklarowanej tablicy dwuwymiarowej 10x10 o nazwie
        //  macierz umieszcza na przekątnej liczby z przedziału od 0 do 9 a poza przekątną 0. Dodatkowo
        //  program, powinien obliczać sumę wyróżnionych w tablicy elementów, tzn. elementów
        //  znajdujących się na jej przekątnej.
        public static void TwoDimensionalArrayDiagonalNumbers()
        {
            int[,] macierz = new int[10,10];    // nazwa narzucona w zadaniu
            int featuredNum = 0;
            Console.WriteLine("Program wyswietla zawartosc tablicy dwuwymiarowej 10 na 10: \n");

            for ( int i = 0; i < macierz.GetLength(0); i++ )
            {
                for ( int j = 0; j < macierz.GetLength(1); j++ )
                {
                    if( i == j)
                    {
                        macierz[i, j] = i;
                        Console.Write($"{macierz[i, j],3}");
                        featuredNum += i;
                    }
                    else
                    {
                        macierz[i, j] = 0;
                        Console.Write($"{macierz[i, j], 3}");
                    }
                }
                Console.WriteLine();    // aby talbica ladnie sie wyswietlala
            }
            Console.WriteLine($"\nSuma wyroznionych elementow w tablicy wynosi: {featuredNum}");
        }
        // Zad 3 ----------------------------------------------------------------------------------------------------------
        //  Napisz program, który w zadeklarowanej tablicy dwuwymiarowej 10x10 umieszcza
        //  w pierwszej kolumnie liczby z przedziału od 0 do 9, w drugiej kolumnie kwadraty tych liczb,
        //  a w pozostałych kolumnach 0. Dodatkowo program, powinien obliczać sumę liczb
        //  znajdujących się w pierwszej kolumnie i sumę liczb znajdujących się w drugiej kolumnie.
        public static void TwoDimensionalArrayFirstTwoCollums()
        {
            int[,] array = new int[10,10];
            int sumNumFirst = 0, sumNumSecond = 0;
            Console.WriteLine("Program wyswietla zawartosc tablicy dwuwymiarowej 10 na 10: \n");

            for ( int i = 0; i < array.GetLength(0); i++ )
            {
                for ( int j = 0; j < array.GetLength(1); j++ )
                {
                    switch (j)
                    {
                        case 0:
                            array[i, j] = i;
                            Console.Write($"{array[i, j], 3}");
                            sumNumFirst += array[i, j];
                            break;
                        case 1:
                            array[i, j] = i*i;
                            Console.Write($"{array[i, j],3}");
                            sumNumSecond += array[i, j];
                            break;
                        default:
                            array[i, j] = 0;
                            Console.Write($"{array[i, j],3}");
                            break;
                    }
                }
                Console.WriteLine();    // aby talbica ladnie sie wyswietlala
            }
            Console.WriteLine($"\nSuma liczb znajdyjacych sie w pierwszej kolumnie: {sumNumFirst}");
            Console.WriteLine($"\nSuma liczb znajdyjacych sie w drugiej kolumnie: {sumNumSecond}");
        }
        // Zad 4 ----------------------------------------------------------------------------------------------------------
        //  Napisz program, który w 100-elementowej tablicy jednowymiarowej o nazwie dane
        //  umieszcza liczby z przedziału od 1 do 100, a następnie sumuje liczby parzyste i nieparzyste
        //  należące do tego przedziału.Uwaga: należy zastosować pętlę foreach.
        public static void OneDimensionalArrayOneHundredElements()
        {
            int[] dane = new int[100];  // nazwa narzucona w zadaniu
            int evenSum = 0, oddSum = 0;
            Console.WriteLine("Program sumuje liczby parzyste i nieparzyste z przedzialu od 1 do 100 znajdujace sie w tablicy");

            for ( int i = 0; i < dane.Length; i++ )
            {
                dane[i] = i+1;
            }

            foreach ( int number in dane )   // foreach narzucone w zadaniu 
            {
                if( number % 2 == 0)    //sumowanie parzystych
                {
                    evenSum += number;
                }
                if (number % 2 == 1)    //sumowanie nieparzystych
                {
                    oddSum += number;
                }
            }
            Console.WriteLine($"\nSuma liczb parzystych od 1 do 100 wynosi: {evenSum}");
            Console.WriteLine($"\nSuma liczb nieparzystych od 1 do 100 wynosi: {oddSum}");
        }
        // Zad 5 ----------------------------------------------------------------------------------------------------------
        //  Dane są dwie macierze 10x10 o nazwach a i b. Macierz a zawiera następujące elementy:
        //  a jest 10/10 i wypelniona samymi 4
        //  b jest 10/10 i wypelniona samymi 6
        //  Napisz program, który dodaje obie macierze: c = a + b
        public static void TwoDimensionalArrayTwoMatricesTenByTen()
        {
            int[,] a = new int[10, 10];     // nazwa narzucona w zadaniu
            int[,] b = new int[10, 10];     // nazwa narzucona w zadaniu
            int[,] c = new int[10, 10];     // nazwa narzucona w zadaniu
            Console.WriteLine("Program wyswietla dwie tablice dwuwymiarowe a i b oraz dwuwymiarowa tablice c ktora jest suma dwoch poprzednich");

            Console.WriteLine("\nMacierz a: \n");
            for ( int i = 0; i < a.GetLength(0); i++ )
            {
                for ( int j = 0; j < a.GetLength(1); j++ )
                {
                    a[i, j] = 4;
                    Console.Write($"{a[i, j],3}");
                }
                Console.WriteLine();    // aby talbica ladnie sie wyswietlala
            }

            Console.WriteLine("\nMacierz b: \n");
            for ( int i = 0; i < b.GetLength(0); i++ )
            {
                for ( int j = 0; j < b.GetLength(1); j++ )
                {
                    b[i, j] = 6;
                    Console.Write($"{b[i, j],3}");
                }
                Console.WriteLine();    // aby talbica ladnie sie wyswietlala
            }

            Console.WriteLine("\nMacierz c = a + b \n");
            for ( int i = 0; i < c.GetLength(0); i++ )
            {
                for ( int j = 0; j < c.GetLength(1); j++ )
                {
                    c[i, j] = a[i, j]+ b[i, j];
                    Console.Write($"{c[i, j], 3}");
                }
                Console.WriteLine();    // aby talbica ladnie sie wyswietlala
            }
        }
        // Zad 6 ----------------------------------------------------------------------------------------------------------
        //  Napisz program, który w tablicy znajduje wartość MAX oraz wartość MIN oraz pozycje tych wartości w tablicy dla:
        //  a) Tablicy jednowymiarowej 100 - elementowej.
        //  b) Tablicy dwuwymiarowe 10x10.
        //  Uwaga: wartości w tablicy należy wypełnić wartościami losowymi całkowitymi z przedziału od 0 do 99.
        //  Program ma wyświetlać całą tablicę z wygenerowanymi wartościami oraz wartościami max,
        //  min oraz pozycjami w tablicy.
        public static void TwoDimensionalArrayAndOneDimensionalArray()
        {
            Random random = new Random();
            int minimumNumber = 100, maximumNumber = -1, positionMinNumOne = 0, positionMaxNumOne = 0;
            string positionMinNumTwo = "", positionMaxNumTwo = "";

            // A ----------------------------------------------------------------------------------------------------------
            int[] arrayOneDimensional = new int[100];
            Console.WriteLine("Program wyswietla tablice jednowymiarowa 100 elementowa z losowymi wartosciami od 0 do 99 a nastepnie wyswietla wartosc minimalna i maksymalna znajdujaca sie w tablicy oraz ich pozycje \n");
            
            for ( int i = 0; i < arrayOneDimensional.Length; i++ )
            {
                int randomNumber = random.Next(0, 100);
                arrayOneDimensional[i] = randomNumber;
                Console.Write(arrayOneDimensional[i] + "; ");

                if ( maximumNumber < arrayOneDimensional[i] )
                {
                    maximumNumber = arrayOneDimensional[i];
                    positionMaxNumOne = i;
                }
                if ( minimumNumber > arrayOneDimensional[i] )
                {
                    minimumNumber = arrayOneDimensional[i];
                    positionMinNumOne = i;
                }
            }
            Console.WriteLine($"\n\nWartosc minimalna w tablicy jednowymiarowej to: {minimumNumber}");
            Console.WriteLine($"Jej pozycja w tej tablicy to: {positionMinNumOne}");
            Console.WriteLine($"\nWartosc maksymalna w tablicy jednowymiarowej to: {maximumNumber}");
            Console.WriteLine($"Jej pozycja w tej tablicy to: {positionMaxNumOne}\n");

            // B ----------------------------------------------------------------------------------------------------------
            minimumNumber = 100;
            maximumNumber = -1;
            int[,] arrayTwoDimensional = new int[10,10];
            Console.WriteLine("Program wyswietla tablice dwuwymiarowa 10 na 10 elementowa z losowymi wartosciami od 0 do 99 a nastepnie wyswietla wartosc minimalna i maksymalna znajdujaca sie w tablicy oraz ich pozycje \n");

            for ( int i = 0; i < arrayTwoDimensional.GetLength(0); i++ )
            {
                for ( int j = 0; j < arrayTwoDimensional.GetLength(1); j++ ) 
                {
                    int randomNumber = random.Next(0, 100);
                    arrayTwoDimensional[i,j] = randomNumber;
                    Console.Write($"{arrayTwoDimensional[i, j],3}");

                    if ( maximumNumber < arrayTwoDimensional[i,j] )
                    {
                        maximumNumber = arrayTwoDimensional[i,j];
                        positionMaxNumTwo = $"{i}; {j}";
                    }
                    if ( minimumNumber > arrayTwoDimensional[i,j] )
                    {
                        minimumNumber = arrayTwoDimensional[i,j];
                        positionMinNumTwo = $"{i}; {j}";
                    }
                }
            Console.WriteLine();    // aby talbica ladnie sie wyswietlala
            }
            Console.WriteLine($"\n\nWartosc minimalna w tablicy dwuwymiarowej to: {minimumNumber}");
            Console.WriteLine($"Jej pozycja w tej tablicy to: {positionMinNumTwo}");
            Console.WriteLine($"\nWartosc maksymalna w tablicy dwuwymiarowej to: {maximumNumber}");
            Console.WriteLine($"Jej pozycja w tej tablicy to: {positionMaxNumTwo}\n");
        }
        // Zad 7 ----------------------------------------------------------------------------------------------------------
        //  Napisz program, który w tablicy znajduje wprowadzoną z klawiatury wartość dla:
        //  a) Tablicy jednowymiarowej 100 - elementowej.
        //  b) Tablicy dwuwymiarowe 10x10.
        //  Uwaga: wartości w tablicy należy wypełnić wartościami losowymi całkowitymi z przedziału od 0 do 99.
        //  Program ma wyświetlać całą tablicę z wygenerowanymi wartościami oraz pozycją znalezionej liczby.
        //  Dodatkowo należy wyświetlić ile cykli wykonał program w celu znalezienia szukanej liczby.
        public static void UserSearchNumberInArrays()
        {
            Random random = new Random();

            // A ----------------------------------------------------------------------------------------------------------
            int[] arrayOneDimensional = new int[100];
            string userChoseOne;
            int userChoseOneInt, cycleCountOne = 0;
            bool isValid = false, isFound = false;
            Console.WriteLine("Program wyswietla tablice jednowymiarowa 100 elementowa z wartosciami losowymi od 0 do 99 i wypisuje ile cykli musial wykonac aby znalezc liczbe wpisana przez uzytkownika oraz jej pozyce");
            Console.WriteLine("Podaj liczbe od 0 do 99 dla tablicy jednowymiarowej");
            userChoseOne = Console.ReadLine();
            isValid = int.TryParse(userChoseOne, out userChoseOneInt);

            if ( isValid == false || userChoseOneInt > 99 || userChoseOneInt < 0)       // Walidacja
            {
                Console.WriteLine("\nPodano niepoprawna liczbe dla tablicy jednowymiarowej");
                return;
            }

            for ( int i = 0; i < arrayOneDimensional.Length; i++ )
            {
                arrayOneDimensional[i] = random.Next(0, 100);
                Console.Write(arrayOneDimensional[i] + "; ");
            }

            for ( int i = 0; i < arrayOneDimensional.Length; i++ ) {
                cycleCountOne += 1;
                if ( arrayOneDimensional[i] == userChoseOneInt )
                {
                    Console.WriteLine($"\n\nTwoja liczba zostala znaleziona w {cycleCountOne} cyklu");
                    Console.WriteLine($"Jej pozycja to: {i}\n");
                    isFound = true;
                    break;
                }
            }

            if( isFound == false )
            {
                Console.WriteLine($"\nTwoja liczba nie zostala znaleziona tablicy jednowymiarowej czyli ta tablica nie zawiera takiej liczby");
            }

            // B ----------------------------------------------------------------------------------------------------------
            int[,] arrayTwodimentional = new int[10, 10];
            string userChoseTwo;
            int userChoseTwoInt, cycleCountTwo = 0;
            isValid = false; 
            isFound = false;
            Console.WriteLine("Program wyswietla tablice dwuwymiarowa 10 na 10 z wartosciami losowymi od 0 do 99 i wypisuje ile cykli musial wykonac aby znalezc liczbe wpisana przez uzytkownika oraz jej pozyce");
            Console.WriteLine("Podaj liczbe od 0 do 99 dla tablicy dwuwymiarowej");
            userChoseTwo = Console.ReadLine();
            isValid = int.TryParse(userChoseTwo, out userChoseTwoInt);

            if (isValid == false || userChoseTwoInt > 99 || userChoseTwoInt < 0)       // Walidacja
            {
                Console.WriteLine("\nPodano niepoprawna liczbe dla tablicy dwuwymiarowej");
                return;
            }

            for (int i = 0; i < arrayTwodimentional.GetLength(0); i++)
            {
                for (int j = 0; j < arrayTwodimentional.GetLength(1); j++)
                {
                    arrayTwodimentional[i,j] = random.Next(0, 100);
                    Console.Write($"{arrayTwodimentional[i, j], 3}");
                }
                Console.WriteLine();    // aby talbica ladnie sie wyswietlala
            }

            for (int i = 0; i < arrayTwodimentional.GetLength(0); i++)
            {
                for (int j = 0; j < arrayTwodimentional.GetLength(1); j++)
                {
                    cycleCountOne += 1;
                    if (arrayTwodimentional[i,j] == userChoseTwoInt)
                    {
                        Console.WriteLine($"\n\nTwoja liczba zostala znaleziona w {cycleCountOne} cyklu");
                        Console.WriteLine($"Jej pozycja to: {i}, {j}\n");
                        isFound = true;
                        break;
                    }
                }
                Console.WriteLine();    // aby talbica ladnie sie wyswietlala
            }

            if (isFound == false)
            {
                Console.WriteLine($"\nTwoja liczba nie zostala znaleziona tablicy jednowymiarowej czyli ta tablica nie zawiera takiej liczby");
            }
        }
        // Zad 8 ----------------------------------------------------------------------------------------------------------
        //  Napisz program tworzący strukturę tablicy nieregularnej, widocznej na rysunku 4, która
        //  przechowuje podane liczby całkowite.Uwaga: dane zawarte w tablicy należy wyświetlić na ekranie zgodnie z przykładem (*). 
        public static void JaggedArray()
        {
            int[][] jaggedArray = new int[4][]
            {
                new int[] { 1, 2, 3, 4 },
                new int[] { 5, 6 },
                new int[] { 7, 8, 9 },
                new int[] { 10 }
            };

            for( int i = 0;i < jaggedArray.GetLength(0); i++ )
            {
                Console.Write($"Tablica[{i}] = ");
                for ( int j = 0; j < jaggedArray[i].Length; j++)
                {
                    Console.Write("[" + jaggedArray[i][j] + "]");
                }
                Console.WriteLine(); // aby talbica ladnie sie wyswietlala
            }
        }
    }
}