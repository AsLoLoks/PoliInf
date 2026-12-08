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
        public static void DispleyArray()
        {
            int[] data = new int[10]; // nie nazywaj array/tablica
            Console.WriteLine(" Program wyswietla zawartosc tablicy jednowymiarowej 10 elementowej: ");

            for ( int i = 0; i < data.Length; i++ )
            {
                data[i] = i;
                Console.WriteLine($"Dane [{i}]: {data[i]}"); //$"Dane [{i}] = " + data[i]  //jak formatujesz to jusz czlosc  ": " zamiast =
            }
        }
        // Zad 2 ----------------------------------------------------------------------------------------------------------
        //  Napisz program, który w zadeklarowanej tablicy dwuwymiarowej 10x10 o nazwie
        //  macierz umieszcza na przekątnej liczby z przedziału od 0 do 9 a poza przekątną 0. Dodatkowo
        //  program, powinien obliczać sumę wyróżnionych w tablicy elementów, tzn. elementów
        //  znajdujących się na jej przekątnej.
        public static void SumDiagonalMatrixNum()
        {
            int[,] matrix = new int[10,10];    // nazwa narzucona w zadaniu //poprzednio tez ale tam dalas array? taka jak w zadaniu ale po angielski // ale w wiekszosci to ty programujesz a nie zadanie nie powinno nazucac, jak tak to tylko jak wyswietlamy urzytkownikowi
            int featuredNum = 0;
            Console.WriteLine("Program wyswietla zawartosc tablicy dwuwymiarowej 10 na 10: \n");

            for ( int i = 0; i < matrix.GetLength(0); i++ )
            {
                for ( int j = 0; j < matrix.GetLength(1); j++ )
                {
                    if( i == j)
                    {
                        matrix[i, j] = i;
                        Console.Write($"{matrix[i, j],3}");
                        featuredNum += i;
                    }
                    else
                    {
                        matrix[i, j] = 0;
                        Console.Write($"{matrix[i, j], 3}");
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
        public static void CountMatrixFirstTwoCollumns()
        {
            int[,] squerdMatrix = new int[10,10];
            int sumNumFirstColumn = 0, sumNumSecondColumn = 0;  //+Column
            Console.WriteLine("Program wyswietla zawartosc tablicy dwuwymiarowej 10 na 10: \n");

            for ( int i = 0; i < squerdMatrix.GetLength(0); i++ )
            {
                for ( int j = 0; j < squerdMatrix.GetLength(1); j++ )
                {
                    switch (j) //nie robil bym tego switchem ale nie jest zly
                    {
                        case 0:
                            squerdMatrix[i, j] = i;
                            Console.Write($"{squerdMatrix[i, j], 3}");
                            sumNumFirstColumn += squerdMatrix[i, j];
                            break;
                        case 1:
                            squerdMatrix[i, j] = i*i;
                            Console.Write($"{squerdMatrix[i, j],3}");
                            sumNumSecondColumn += squerdMatrix[i, j];
                            break;
                        default:
                            squerdMatrix[i, j] = 0;
                            Console.Write($"{squerdMatrix[i, j],3}");
                            break;
                    }
                }
                Console.WriteLine();    // aby talbica ladnie sie wyswietlala
            }
            Console.WriteLine($"\nSuma liczb znajdyjacych sie w pierwszej kolumnie: {sumNumFirstColumn}");
            Console.WriteLine($"\nSuma liczb znajdyjacych sie w drugiej kolumnie: {sumNumSecondColumn}");
        }
        // Zad 4 ----------------------------------------------------------------------------------------------------------
        //  Napisz program, który w 100-elementowej tablicy jednowymiarowej o nazwie dane
        //  umieszcza liczby z przedziału od 1 do 100, a następnie sumuje liczby parzyste i nieparzyste
        //  należące do tego przedziału.Uwaga: należy zastosować pętlę foreach.
        public static void SumOddAndEvenArray()
        {
            int[] data = new int[100];  // nazwa narzucona w zadaniu
            int evenSum = 0, oddSum = 0;
            Console.WriteLine("Program sumuje liczby parzyste i nieparzyste z przedzialu od 1 do 100 znajdujace sie w tablicy");

            for ( int i = 0; i < data.Length; i++ ) // populacja tablicy
            {
                data[i] = i+1;
            }

            foreach ( int number in data )   // foreach narzucone w zadaniu 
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
        public static void SumMatrixes()
        {
            int[,] matrixA = new int[10, 10];     // nazwa narzucona w zadaniu  // nie lubimy samych literek chyba ze rownania to wmiare
            int[,] matrixB = new int[10, 10];     // nazwa narzucona w zadaniu
            int[,] matrixC = new int[10, 10];     // nazwa narzucona w zadaniu
            Console.WriteLine("Program wyswietla dwie tablice dwuwymiarowe a i b oraz dwuwymiarowa tablice c ktora jest suma dwoch poprzednich");

            Console.WriteLine("\nMacierz a: \n");
            for ( int i = 0; i < matrixA.GetLength(0); i++ )
            {
                for ( int j = 0; j < matrixA.GetLength(1); j++ )
                {
                    matrixA[i, j] = 4;
                    Console.Write($"{matrixA[i, j],3}");
                }
                Console.WriteLine();    // aby talbica ladnie sie wyswietlala
            }

            Console.WriteLine("\nMacierz b: \n");
            for ( int i = 0; i < matrixB.GetLength(0); i++ )
            {
                for ( int j = 0; j < matrixB.GetLength(1); j++ )
                {
                    matrixB[i, j] = 6;
                    Console.Write($"{matrixB[i, j],3}");
                }
                Console.WriteLine();    // aby talbica ladnie sie wyswietlala
            }

            Console.WriteLine("\nMacierz c = a + b \n");
            for ( int i = 0; i < matrixC.GetLength(0); i++ )
            {
                for ( int j = 0; j < matrixC.GetLength(1); j++ )
                {
                    matrixC[i, j] = matrixA[i, j]+ matrixB[i, j];
                    Console.Write($"{matrixC[i, j], 3}");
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
        // niby ma myc wartość nie wartosci ale nasz program obsuguje pierwszom bo < gdyby <= to ostatniom min/max wartosc (nie uwzglednia powturek)
        //moglo byc w 2 funkcjach
        public static void FindMinAndMaxForArrayAndMatrix() // nie wiem czy and ale jak wyrzej to i dalej
        {
            Random random = new Random();
            //jedno formatowanie jak bylo Num zostaje num nie Number + min i max som git
            int minNum = 100, maxNum = -1, positionMinNumOne = 0, positionMaxNumOne = 0; // powinnismy narpierw zapopulowac potem wziosc wartos do i=0 ale tu ujdzie
            
            // A ----------------------------------------------------------------------------------------------------------
            int[] arrayOneDimensional = new int[100]; // nie wiem jak to lepiej nazwac
            Console.WriteLine("Program wyswietla tablice jednowymiarowa 100 elementowa z losowymi wartosciami od 0 do 99 a nastepnie wyswietla wartosc minimalna i maksymalna znajdujaca sie w tablicy oraz ich pozycje \n");
            
            for ( int i = 0; i < arrayOneDimensional.Length; i++ )
            {
                arrayOneDimensional[i] = random.Next(0, 100); // nie trzeba zmienej
                Console.Write(arrayOneDimensional[i] + "; ");

                if ( maxNum < arrayOneDimensional[i] )
                {
                    maxNum = arrayOneDimensional[i];
                    positionMaxNumOne = i;
                }
                if ( minNum > arrayOneDimensional[i] )
                {
                    minNum = arrayOneDimensional[i];
                    positionMinNumOne = i;
                }
            }
            Console.WriteLine($"\n\nWartosc minimalna w tablicy jednowymiarowej to: {minNum}");
            Console.WriteLine($"Jej pozycja w tej tablicy to: {positionMinNumOne}");
            Console.WriteLine($"\nWartosc maksymalna w tablicy jednowymiarowej to: {maxNum}");
            Console.WriteLine($"Jej pozycja w tej tablicy to: {positionMaxNumOne}\n");

            // B ----------------------------------------------------------------------------------------------------------
            minNum = 100;
            maxNum = -1;
            string positionMinNumTwo = "", positionMaxNumTwo = ""; // to mogla byc tablica int[2] albo int i mnozymy 2 wartosc X10 wiec i=4 j=2 dalo by 24 i potem mozemy odkodowac tylko zera dajo problem wiec moze 1XY 124 jakos takos cie cos robilo
            //ale tutaj string jest git bo nic z tym potem nie robimy

            int[,] arrayTwoDimensional = new int[10,10];
            Console.WriteLine("Program wyswietla tablice dwuwymiarowa 10 na 10 elementowa z losowymi wartosciami od 0 do 99 a nastepnie wyswietla wartosc minimalna i maksymalna znajdujaca sie w tablicy oraz ich pozycje \n");

            for ( int i = 0; i < arrayTwoDimensional.GetLength(0); i++ )
            {
                for ( int j = 0; j < arrayTwoDimensional.GetLength(1); j++ ) 
                {
                    int randomNumber = random.Next(0, 100);
                    arrayTwoDimensional[i,j] = randomNumber;
                    Console.Write($"{arrayTwoDimensional[i, j],3}");

                    if ( maxNum < arrayTwoDimensional[i,j] )
                    {
                        maxNum = arrayTwoDimensional[i,j];
                        positionMaxNumTwo = $"{i}; {j}";
                    }
                    if ( minNum > arrayTwoDimensional[i,j] )
                    {
                        minNum = arrayTwoDimensional[i,j];
                        positionMinNumTwo = $"{i}; {j}";
                    }
                }
            Console.WriteLine();    // aby talbica ladnie sie wyswietlala
            }
            Console.WriteLine($"\n\nWartosc minimalna w tablicy dwuwymiarowej to: {minNum}");
            Console.WriteLine($"Jej pozycja w tej tablicy to: {positionMinNumTwo}");
            Console.WriteLine($"\nWartosc maksymalna w tablicy dwuwymiarowej to: {maxNum}");
            Console.WriteLine($"Jej pozycja w tej tablicy to: {positionMaxNumTwo}\n");
        }
        // Zad 7 ----------------------------------------------------------------------------------------------------------
        //  Napisz program, który w tablicy znajduje wprowadzoną z klawiatury wartość dla:
        //  a) Tablicy jednowymiarowej 100 - elementowej.
        //  b) Tablicy dwuwymiarowe 10x10.
        //  Uwaga: wartości w tablicy należy wypełnić wartościami losowymi całkowitymi z przedziału od 0 do 99.
        //  Program ma wyświetlać całą tablicę z wygenerowanymi wartościami oraz pozycją znalezionej liczby.
        //  Dodatkowo należy wyświetlić ile cykli wykonał program w celu znalezienia szukanej liczby.
        // znowu obsugujemy 1 zanlesionom liczbe
        //moglo byc w 2 funkcjach
        public static void UserSearchNumberInArrayAndMatrix()
        {
            Random random = new Random();

            // A ----------------------------------------------------------------------------------------------------------
            int[] arrayOneDimensional = new int[100];
            string userChoseString; // potrzebujemy tylko jednej pary bo itak potem nadpisujemy a nie lubimy One Two itd
            bool isValid, isFound = false; // itak potem nadpisujesz isValid
            Console.WriteLine("Program wyswietla tablice jednowymiarowa 100 elementowa z wartosciami losowymi od 0 do 99 i wypisuje ile cykli musial wykonac aby znalezc liczbe wpisana przez uzytkownika oraz jej pozyce");
            Console.WriteLine("Podaj liczbe od 0 do 99 dla tablicy jednowymiarowej");
            userChoseString = Console.ReadLine();
            isValid = int.TryParse(userChoseString,out int userChoseInt);

            if ( isValid == false || userChoseInt > 99 || userChoseInt < 0)       // Walidacja
            {
                Console.WriteLine("\nPodano niepoprawna liczbe dla tablicy jednowymiarowej");
                return; // cudnie <3
            }

            for ( int i = 0; i < arrayOneDimensional.Length; i++ )
            {
                arrayOneDimensional[i] = random.Next(0, 100);
                Console.Write(arrayOneDimensional[i] + "; ");
            }

            for ( int i = 0; i < arrayOneDimensional.Length; i++ ) {
                if ( arrayOneDimensional[i] == userChoseInt )
                {
                    Console.WriteLine($"\n\nTwoja liczba zostala znaleziona w {i+1} cyklu"); // jesli liczymy cykl od 0 to zawsze bedzie zalerzny od pozycji w tym wypadku i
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
            int[,] arrayTwoDimentional = new int[10, 10];     
            isFound = false;
            Console.WriteLine("Program wyswietla tablice dwuwymiarowa 10 na 10 z wartosciami losowymi od 0 do 99 i wypisuje ile cykli musial wykonac aby znalezc liczbe wpisana przez uzytkownika oraz jej pozyce");
            Console.WriteLine("Podaj liczbe od 0 do 99 dla tablicy dwuwymiarowej");
            userChoseString = Console.ReadLine();
            isValid = int.TryParse(userChoseString, out userChoseInt);

            if (isValid == false || userChoseInt > 99 || userChoseInt < 0)       // Walidacja
            {
                Console.WriteLine("\nPodano niepoprawna liczbe dla tablicy dwuwymiarowej");
                return;
            }

            for (int i = 0; i < arrayTwoDimentional.GetLength(0); i++)
            {
                for (int j = 0; j < arrayTwoDimentional.GetLength(1); j++)
                {
                    arrayTwoDimentional[i,j] = random.Next(0, 100);
                    Console.Write($"{arrayTwoDimentional[i, j], 3}");
                }
                Console.WriteLine();    // aby talbica ladnie sie wyswietlala
            }

            for (int i = 0; i < arrayTwoDimentional.GetLength(0); i++)
            {
                for (int j = 0; j < arrayTwoDimentional.GetLength(1); j++)
                {
                    // bylo urzywany z 1 kodu nie zresetowany wiec zle liczyl
                    if (arrayTwoDimentional[i,j] == userChoseInt)
                    {
                        Console.WriteLine($"\n\nTwoja liczba zostala znaleziona w {i*10 + j + 1} cyklu"); // to samo zalerzny od pozycji i zmienia sie co 10 a j jest cyfrom jednosci + 1
                        Console.WriteLine($"Jej pozycja to: {i}, {j}\n");
                        isFound = true;
                        break; // moze byc return ale wiem czemu brake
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
        public static void DisplayJaggedArray()
        {
            int[][] jaggedArray = // tak tez mozna zapisac jak itak mamy ja wpisac manualnie jest prosciej 
            [
                [1, 2, 3, 4], 
                [5, 6],
                [7, 8, 9],
                [10]
            ];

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