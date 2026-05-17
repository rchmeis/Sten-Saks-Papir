using System.ComponentModel.Design;
using System.Threading;

namespace Sten_Saks_Papir
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine("Velkommen til Sten Saks Papir. \nLad os spille sammen!!!");               
            Console.WriteLine("Tryk på en vilkårlig tast for at starte");
            Console.ReadKey();
            Console.ResetColor();

            while (true)
            {

                Random random = new Random();
                int oponent = random.Next(1, 4);
                string oponentstr = "";
                switch (oponent)
                {
                    case 1:
                        oponentstr = "sten";
                        break;
                    case 2:
                        oponentstr = "saks";
                        break;
                    case 3:
                        oponentstr = "papir";
                        break;
                    default:
                        break;
                }
                Console.WriteLine("\nSten");
                Thread.Sleep(1000);
                Console.WriteLine("saks");
                Thread.Sleep(1000);
                Console.WriteLine("papir");
                Thread.Sleep(1000);

                Console.WriteLine("(indtast dit valg)\n");
                string answer = Console.ReadLine();

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"{oponentstr}\n");
                Console.ResetColor();

                Console.ForegroundColor = ConsoleColor.DarkYellow;
                if (oponentstr == answer)
                { Console.WriteLine("WOW! Great minds think alike. Runden er uafgjort!\n"); }
                if (oponentstr == "sten" && answer == "saks")
                { Console.WriteLine("Æv. Du tabte - prøv igen!\n"); }
                if (oponentstr == "sten" && answer == "papir")
                { Console.WriteLine("Tillykke! Du har vundet\n"); }
                if (oponentstr == "saks" && answer == "papir")
                { Console.WriteLine("Arh. Du tabte. Bedre held næste gang!\n"); }
                if (oponentstr == "saks" && answer == "sten")
                { Console.WriteLine("Tillykke! Du har vundet!!!\n"); }
                if (oponentstr == "papir" && answer == "sten")
                { Console.WriteLine("puuuha - du tabte. Bedre held næste gang\n"); }
                if (oponentstr == "papir" && answer == "saks")
                { Console.WriteLine("Tillykke! Du vandt!\n"); }
                Console.ResetColor();

                Console.Write("Tør du prøve igen? Tast ja/nej: ");
                string igen = Console.ReadLine().ToLower();
                if (igen == "ja")
                { Console.WriteLine("Du får 5 sekunder at tænke i ..."); Thread.Sleep(5000); }
                else { break; }


            }

            //simpler/shorter version:
            //while (true)
            //{
            //    Console.Write("indtast dit valg - sten, saks, eller papir: ");
            //    string input = Console.ReadLine().ToLower();

            //    Console.WriteLine("\nSten"); Thread.Sleep(1000);
            //    Console.WriteLine("saks"); Thread.Sleep(1000);
            //    Console.WriteLine("papir"); Thread.Sleep(1000);

            //    Random random = new Random();
            //    int computerInt = random.Next(1,4);
            //    string computer = "";
            //    switch (computerInt)
            //    {
            //        case 1:
            //            computer = "sten";
            //            break;
            //        case 2:
            //            computer = "saks";
            //            break;
            //        case 3:
            //            computer = "papir";
            //            break;
            //        default:
            //            break;
            //    }

            //    if ((input == "sten" && computer == "papir") || (input == "saks" && computer == "sten") || (input == "papir" && computer == "saks"))
            //    {
            //        Console.WriteLine($"\nDu valgte {input} og computeren valgte {computer}. Du tabte.\n\n");       
            //    }
            //    else if (input == computer)
            //    {
            //        Console.WriteLine($"\nUafgjort - Både du og computeren valgte {input}. prøv igen!\n\n");
            //    }
            //    else
            //    {
            //        Console.WriteLine("\nDu har vundet!\n\n");                 
            //    }
            //}












        }
    }
}
