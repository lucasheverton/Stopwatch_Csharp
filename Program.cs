using System;

namespace Stopwatch
{
    class Program
    {
        static void Main(string[] args)
        {
            Menu();
        }

        static void Menu()
        {
            Console.WriteLine("Escolha em qual medida de tempo deseja contar: ");
            Console.WriteLine("---------------------------------------------------");
            Console.WriteLine("Segundos = 20s");
            Console.WriteLine("Minutos = 20m");
            Console.WriteLine("Sair da aplicação = 0");

            string choosenOption = Console.ReadLine() ?? "0";
            int time = choosenOption == "0" ? int.Parse("0") : int.Parse(choosenOption.Substring(0, choosenOption.Length - 1));
            char unity = choosenOption == "0" ? char.Parse("0") : char.Parse(choosenOption.Substring(choosenOption.Length - 1, 1));


            ChooseOptions(time, char.ToLower(unity));
        }

        static void ChooseOptions(int time, char unity)
        {
            Console.Clear();
            switch (unity)
            {
                case 's':
                    Start(time);
                    break;
                case 'm':
                    Start(time * 60);
                    break;
                case '0':
                    Console.WriteLine("Até logo :|");
                    Environment.Exit(0);
                    break;
                default:
                    Console.WriteLine("Opção não encontrada, tente novamente");
                    Console.WriteLine("---------------------------------------------------");
                    Thread.Sleep(1500);
                    Menu();
                    break;
            }
        }

        static void Start(int expectedTime)
        {
            int currentTime = 1;

            while (currentTime <= expectedTime)
            {
                Console.Clear();
                Console.WriteLine($"{currentTime} ...");
                currentTime++;
                Thread.Sleep(50);
            }

            Console.WriteLine("Fim da contagem");
            Console.WriteLine("---------------------------------------------------");
            Console.Clear();
            Menu();
        }
    }
}