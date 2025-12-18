using System;


namespace looparinlämnings_uppgift_6
{
     class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Skriv in ett meddelande: ");
            string meddelande = Console.ReadLine();

            Console.Write("Hur många steg åt höger? ");
            int steg = int.Parse(Console.ReadLine());

            for (int i = 0; i < meddelande.Length; i++)
            {
                for (int j = 0; j < steg; j++)
                {
                    Console.Write(" ");
                }

                Console.WriteLine(meddelande[i]);
            }
        }
    }
}
