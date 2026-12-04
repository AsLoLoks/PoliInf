using System.ComponentModel.Design;
using System.Data;
using System.Diagnostics.Contracts;

namespace PoliInf.ExercisesArrays
{
    public class StringMethods
    {
        int[] characterCount = new int[127];
        int countSmallLetters = 0;
        int countCapitalLetters = 0;
        int countDigits = 0;
        int countWhiteSpaces = 0;
        string censoredCapitalLetters = "";
        int mostSignificantBitValue = -1;
        int decNumber;
        int differensStart = -1;
        string newTextOne = "";
        string newTextTwo = "";
        string textRLE = "";



        public StringMethods(string text)
        {
            // a
            fillCountTableWithZeros();
            countAll(text);
            updateCounters();
            // b
            censorCapitalLetter(text);
            //c
            findMostSignificantBitValue(text);
            // d
            convertHexToDecNumber(text);

            encodeTextRLE(text);
        }


        public StringMethods(string textOne, string textTwo)
        {
            //powinnien miec tez poprzednie funkcje bo nie znamy wynikow wewnetrznych zmiennych czy cos bo mamy gety
            findStartOfADifferencStart(textOne, textTwo);
            changeTextsContent(textOne, textTwo);
        }

        void encodeTextRLE(string text)
        {
            string encodedString = "";
            char currentCharacter = text[0];
            int count = 0;

            for(int i = 0; i < text.Length; i++)
            {
                if(text[i] == currentCharacter)
                {
                    count++;
                }
                else
                {
                    encodedString += currentCharacter + count.ToString();
                    currentCharacter = text[i];
                    count = 1;
                    // if()   !!!!!! nie leci z ostatnim znakiem jak jest pojedynczy
                }
            }

            textRLE = encodedString;
            return;
        }

        public string GetTextRLE()
        {
            return textRLE;
        }

        void changeTextsContent(string textOne, string textTwo)
        {
            string constructTextOne = "";
            string constructTextTwo = "";

            if (textOne.Length < textTwo.Length)
            {
                for ( int i = textOne.Length; i < textTwo.Length; i++ )
                {
                    textOne += " ";
                }
            }
            else
            {
                for ( int i = textTwo.Length; i < textOne.Length; i++ )
                {
                    textTwo += " ";
                } 
            }
            
            for ( int i = 0; i < textOne.Length; i++)
            {
                if ( i % 2 == 0)    // parzyste
                {
                    constructTextOne += textOne[i];
                    constructTextTwo += textTwo[i];
                }
                else    // nieparzyste
                {
                    constructTextOne += textTwo[i];
                    constructTextTwo += textOne[i];
                }

                /*if( i < minLength){
                    if ( i % 2 == 0)    // parzyste
                    {
                        constructTextOne += textOne[i];
                        constructTextTwo += textTwo[i];
                    }
                    else    // nieparzyste
                    {
                        constructTextOne += textTwo[i];
                        constructTextTwo += textOne[i];
                    }
                }
                else
                {
                    if ()
                    {
                        
                    }
                }
                if ( textOne.Length > i && textTwo.Length > i )
                {
                    if ( i % 2 == 0)    // parzyste
                    {
                        constructTextOne += textOne[i];
                        constructTextTwo += textTwo[i];
                    }
                    else    // nieparzyste
                    {
                        constructTextOne += textTwo[i];
                        constructTextTwo += textOne[i];
                    }
                }
                if ( textOne.Length <= i)
                {
                    if ( i % 2 == 0)    // parzyste
                    {
                        constructTextTwo += textTwo[i];
                    }
                    else    // nieparzyste
                    {
                        constructTextOne += textTwo[i];
                    }
                }
                if ( textTwo.Length <= i )
                {
                   if ( i % 2 == 0)    // parzyste
                    {
                        constructTextOne += textOne[i];
                    }
                    else    // nieparzyste
                    {
                        constructTextTwo += textOne[i];
                    } 
                }*/
            }
            newTextOne = constructTextOne;
            newTextTwo = constructTextTwo;
            return;
        }

        void findStartOfADifferencStart(string textOne, string textTwo)
        {
            int minLength = textOne.Length;
            if (textOne.Length > textTwo.Length)
            {
                minLength = textTwo.Length;
            }

            for(int i = 0; i < minLength; i++)
            {
                if(textOne[i] != textTwo[i])
                {
                    differensStart = i+1;
                    return;
                }
            }
            differensStart = minLength; // som w calosci
            return;

        }
        
        public string GetNewTextOne()
        {
            return newTextOne;
        } 
        public string GetNewTextTwo()
        {
            return newTextTwo;
        }
        public int GetDifferensStart()
        {
            return differensStart;
        }
        
        public string GetCensoredCapitalText()
        {
            return censoredCapitalLetters;
        }

        
        public int GetMostImportantBitValue()
        {
            return mostSignificantBitValue;
        }

        public int GetHexToDecNumber()
        {
            return decNumber;
        }

        // d) Wczytaj 4-cyfrową liczbę szesnastkową (np. 1A3F) i wyznacz jej odpowiednik dziesiętny (tu:6719).
        //     – Wskazówka: zamień każdą cyfrę na wartość 0–15 instrukcją if (osobno cyfry '0'–'9' i litery 'A'–'F'), a wynik licz schematem Hornera: wynik = wynik * 16 + wartosc.
        //     – Do sprawdzenia wyniku: Convert.ToInt32(tekst, 16) – ale w zadaniu należy napisać konwersję samodzielnie.

        void convertHexToDecNumber(string hex)
        {
            if (hex.Length != 4)
            {
                decNumber = -1;
                return;
            }
            for ( int i = 0; i < hex.Length; i++)
            {   // 65-A - 70 - F
                if (!((hex[i] >= '0' && hex[i] <= '9') || (hex[i] >= 'A' && hex[i] <= 'F')))
                {
                    decNumber = -1;
                    return;
                }
            }
            decNumber = 0;
            for(int i = 0; i < hex.Length; i++)
            {
                if (hex[i] >= '0' && hex[i] <= '9')
                {
                    decNumber = decNumber*16 + hex[i]-48;
                }
                if (hex[i] >= 'A' && hex[i] <= 'F')
                {
                    decNumber = decNumber * 16 + hex[i] - 55;
                }
            }
            return;
        }

        void findMostSignificantBitValue(string bits)
        {
            for (int i = 0; i < bits.Length; i++)
            {
                if(bits[i] != '1' && bits[i] != '0' || bits.Length != 8)
                {
                    mostSignificantBitValue = -1;
                    return;
                }
            }
            // c) Wczytaj 8-bitową liczbę binarną (np. 00101100) i wypisz wagę najbardziej znaczącej jedynki (tu: 32).
            //     – Wskazówka: pierwsza jedynka od lewej na pozycji i ma wagę 2^(7 − i). Sprawdź, czy wczytano dokładnie 8 znaków 0 lub 1.
          
            for (int i = 0; i < bits.Length; i++)
            {
                if (bits[i] == '1')
                {
                        // wynikk = 2^ (7-1)
                    mostSignificantBitValue = (int) Math.Pow(2,bits.Length -1 -i);
                    return;
                }
                mostSignificantBitValue = 0;
            }
            return;
        }

        void censorCapitalLetter(string text)
        {
            for ( int i = 0; i < text.Length; i++)
            {
                if( text[i] >= 65 && text[i] < 91)
                {
                    censoredCapitalLetters += "*";
                }
                else
                {
                    censoredCapitalLetters += text[i];
                }
            }
        }

        void fillCountTableWithZeros()
        {
            for(int i = 0; i < characterCount.Length; i++)
            {
                characterCount[i] = 0;
            }
        }

        //  countCapitalLetters = 0;
        //     for(int i = 65; i < 91; i++)  //A-Z
        //     {
        //         countCapitalLetters += characterCount[i];
        //     }

       

        void countAll(string text)
        {
            for(int i = 0; i < text.Length; i++)
            {
                char character = text[i];
                if(character > 127) continue;
                characterCount[character]++;
            }
        }
        void updateCounters(){

            countCapitalLetters = 0;
            for(int i = 65; i < 91; i++)  //A-Z
            {
                countCapitalLetters += characterCount[i];
            }
            countSmallLetters = 0;
            for(int i = 97; i < 123; i++)  //a-z
            {
                countSmallLetters += characterCount[i];
            }
            countDigits = 0;
            for(int i = 48; i < 58; i++)  //0-9
            {
                countDigits += characterCount[i];
            }
            countWhiteSpaces = characterCount[9] + characterCount[10] + characterCount[32]; // tab /n space

        }
        public int GetCounterLetters()
        {
            return countCapitalLetters + countSmallLetters;
        }

        public int GetCounterDigits()
        {
            return countDigits;
        }

        public int GetCounterWhiteSpaces()
        {
            return countWhiteSpaces;
        }
    }
}