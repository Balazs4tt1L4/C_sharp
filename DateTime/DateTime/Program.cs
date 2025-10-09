using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DateTimeNS
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //1.
            DateTime now = DateTime.Now;

            if (now.Hour < 12 && now.Hour > 6)
            {
                Console.WriteLine("Jó reggelt!");
            }
            else if (now.Hour > 12 && now.Hour < 18)
            {
                Console.WriteLine("Jó napot!");
            }
            else if (now.Hour > 18 && now.Hour < 22)
            {
                Console.WriteLine("Jó estét!");
            }
           else if (now.Hour > 22 && now.Hour < 6)
            {
                Console.WriteLine("Jó éjszakát!");
            }


            //2.
            Console.WriteLine("Hány évre szeretné betenni a bankba a pénzét: ");
            int ev = int.Parse(Console.ReadLine());
            Console.WriteLine("Mekkora összeget szeretne betenni: ");
            int osszeg = int.Parse(Console.ReadLine());
            Console.WriteLine("Hány % lesz a lekötés kamata? ");
            double kamat = double.Parse(Console.ReadLine());


            for (int i = 0; i < ev; i++)
            {
                osszeg += (int)(osszeg * kamat / 100);
            }
            Console.WriteLine($"A {ev} év múlva a lekötött összeg: {osszeg} Ft");


            //3
            /*
             Készítsünk programot, amely az alábbi számításokat valósítja meg. Egy százméteres futás résztvevője a táv feléig egyenletesen gyorsul, majd az utolsó tíz méteren egyenletesen lassul.
A program kérje be a futó kezdő sebességét (m/s) egy adott intervallumon belül (3.00 - 5.00), és írja ki tíz méterenként a futó aktuális sebességét km/h-ban!
             */
            Console.WriteLine("Kérem adja meg a kezdő sebességet (3.00 - 5.00 m/s): ");
            double sebesseg = double.Parse(Console.ReadLine());
            if (sebesseg < 3 || sebesseg > 5)
            {
                Console.WriteLine("Hibás adat!");
            }
            else
            {
                double gyorsulas = sebesseg / 50;
                for (int i = 10; i <= 100; i += 10)
                {
                    if (i <= 50)
                    {
                        sebesseg += gyorsulas * 10;
                    }
                    else if (i > 90)
                    {
                        sebesseg -= gyorsulas * 10;
                    }
                    Console.WriteLine($"{i} méternél a sebesség: {sebesseg * 3.6:F2} km/h");
                }
            }






        }
    }
}
