using System;

class Program
{
    static void Main()
    {
        Console.Write("Podaj liczbę poziomów choinki (3-15): ");
        int poziomy = int.Parse(Console.ReadLine());

        if (poziomy < 3)
        {
            Console.WriteLine("choinka musi mieć min. 3 poziomy");
            return;
        }
        if (poziomy > 15)
        {
            Console.WriteLine("choinka jest za duża");
            return;
        }

        Console.Write("podaj liczbę prezentów (0 - 4): ");
        int prezenty = int.Parse(Console.ReadLine());

        int wysokoscPnia = 2;
        if (poziomy >= 6 && poziomy <= 9)
        {
            wysokoscPnia = 3;
        }
        else if (poziomy >= 10)
        {
            wysokoscPnia = 4;
        }

        int calkowitaWysokosc = poziomy * 2;
        Random losuj = new Random();
        char[] ozdoby = { '*', '@', '#', '$', ' ' };


        for (int s = 0; s < calkowitaWysokosc; s++)
        {
            Console.Write(" ");
        }
        Console.WriteLine("*");


        for (int p = 1; p <= poziomy; p++)
        {

            int wciecie1 = calkowitaWysokosc - (p * 2 - 1);
            for (int s = 0; s < wciecie1; s++) Console.Write(" ");

            Console.Write("/");
            int srodek1 = (p * 2 - 1) * 2 - 1;
            for (int i = 0; i < srodek1; i++)
            {
                if (p == 1)
                {
                    Console.Write(" ");
                }
                else
                {

                    if (i % 2 == 1 && losuj.Next(0, 10) < 6)
                        Console.Write(ozdoby[losuj.Next(0, ozdoby.Length - 1)]);
                    else
                        Console.Write(" ");
                }
            }
            Console.WriteLine("\\");


            int wciecie2 = calkowitaWysokosc - (p * 2);
            for (int s = 0; s < wciecie2; s++) Console.Write(" ");

            Console.Write("/");
            int srodek2 = (p * 2) * 2 - 1;
            for (int i = 0; i < srodek2; i++)
            {
                Console.Write("_");
            }
            Console.WriteLine("\\");
        }


        for (int i = 1; i <= wysokoscPnia; i++)
        {
            int wcieciePnia = calkowitaWysokosc - 1;

            if (i < wysokoscPnia)
            {

                for (int s = 0; s < wcieciePnia; s++) Console.Write(" ");
                Console.WriteLine("| |");
            }
            else
            {

                int lewePrezenty = prezenty / 2;
                int prawePrezenty = prezenty - lewePrezenty;


                int wciecieZPrezentami = wcieciePnia - (lewePrezenty * 4);
                if (wciecieZPrezentami < 0) wciecieZPrezentami = 0;

                for (int s = 0; s < wciecieZPrezentami; s++) Console.Write(" ");


                for (int lp = 0; lp < lewePrezenty; lp++)
                {
                    char znakPrezentu = (lp % 2 == 0) ? '#' : '&';
                    Console.Write("[" + znakPrezentu + "] ");
                }


                Console.Write("|_|");

                for (int pp = 0; pp < prawePrezenty; pp++)
                {
                    char znakPrezentu = (pp % 2 == 0) ? '@' : '#';
                    Console.Write(" [" + znakPrezentu + "]");
                }
                Console.WriteLine();
            }

        }
    }
}