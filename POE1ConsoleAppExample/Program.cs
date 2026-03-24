using System;
using System.Media;
using System.IO;

namespace POE1ConsoleAppExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string userInput = "";

            Console.ForegroundColor = ConsoleColor.Green;
            

            Console.WriteLine("Welcome to the cybersecurity example");
            Console.WriteLine("Type Exit to quit the program");
            Console.WriteLine("Ask me anything about cybersecurity and I will try to answer it!");

            Console.WriteLine("                          .,aad88888888888baa,.\r\n                     ,ad8888888888888888888888888ba,.\r\n                 ,ad888888888888888888888888888888888ba,\r\n              ,ad888888888P\"\"'            \"\"\"Y88888888888ba.\r\n            ,d88888888P\"\"                       \"\"Y888888888ba\r\n          a888888888\"                               \"\"Y88888888b,\r\n        ,888888888b,                                   \"\"Y8888888b,\r\n       d888888888888b,                                    \"Y8888888b,\r\n     ,8888888' \"888888b,                                    \"Y8888888b\r\n    ,888888\"     \"Y88888b,                                    \"Y888888b\r\n   ,888888'        \"Y88888b,                                    \"888888b\r\n  ,888888'     a,  8a\"Y88888b,                                   `888888a\r\n ,888888'      `8, `8) \"Y88888b,                  ,adPPRg,        `888888,\r\n 888888'        8)  ]8   \"Y88888b,            ,ad888888888b        Y88888b\r\nd88888P        ,8' ,8'     \"Y88888b,      ,gPPR888888888888        `888888,\r\n888888'       ,8' ,8'        \"Y88888b,,ad8\"\"   `Y888888888P         )88888)\r\n888888        8)  8)           \"Y888888\"        (8888888\"\"          (88888)\r\n888888        8,  8,          ,ad8Y88888b,      d888\"\"              d88888)\r\n888888        `8, `8,     ,ad8\"\"   \"Y88888b,,ad8\"\"                  888888)\r\n888888         `8, `\" ,ad8\"\"         \"Y88888b\"                     ,888888'\r\nY88888,           ,gPPR8b           ,ad8Y88888b,                   d888888\r\n`88888b          dP:::::Yb      ,ad8\"\"   \"Y88888b,                ,888888P\r\n 888888,         8):::::(8  ,ad8\"\"         \"Y88888b,              d888888'\r\n `888888,        Yb:;;;:d888\"\"               \"Y88888b,           d888888P\r\n  Y888888,        \"8ggg8P\"                     \"Y88888b,       ,d888888P\r\n   Y88888b,                                      \"Y88888b,    ,8888888\"\r\n    Y88888b,                                       \"Y88888b, d8888888\"\r\n     Y888888,                                        \"Y888888888888P'\r\n      \"888888b,                                        \"8888888888\"\r\n        Y888888b,                                     ,888888888\"\r\n          Y8888888ba,                              ,a888888888\"\r\n            \"Y88888888ba,._                   .,ad888888888P\"\r\n               \"Y88888888888bbaa,,_____,,aadd88888888888\"\"\r\n                   \"Y8888888888888888888888888888888\"\"  Normand\r\n                       \"\"Y888888888888888888888P\"\"      Veilleux\r\n                              \"\"\"\"\"\"\"\"\"\"\"\"\"\"\r\n");

            // create sound player object

            //1.Right-click on the project in Solution Explorer
            //2.Select "Manage NuGet Packages"
            //3.Search for "System.Windows.Extensions"
            //4.Click Install

            //Create relative path to Media\hello.mp3
            string soundPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Media", "go.wav");

            Console.WriteLine(soundPath);
            SoundPlayer player = new SoundPlayer(soundPath);
            player.Play();
            

            Console.ReadLine();

            Console.Clear();

            while (!userInput.Equals("Exit"))
            {
                Console.WriteLine("What would you like to know more about?\nYour response:");
                userInput = Console.ReadLine() ?? "";

                Console.Clear();
            }
        }
    }
}