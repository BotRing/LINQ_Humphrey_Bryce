using System;
using System.Linq;

namespace LINQ_Humphrey_Bryce
{
    class Program
    {
        static void Main(string[] args)
        {
            Game[] games = new Game[]       // Games in game list
            {
                new Game("Minecraft", 'E', "Action-Adventure"),
                new Game("CS-GO", 'M', "FPS"),
                new Game("Elden Ring", 'M', "Action-Adventure"),
                new Game("Valorent", 'T', "FPS"),
                new Game("Halo 3", 'M', "Action FPS"),
                new Game("ZombCube", 'E', "FPS Survival"),
                new Game("Magnet Destroyer", 'E', "Hyper-Casdual"),
                new Game("Paddel Balls", 'E', "Arcade Casual"),
                new Game("Rocket League", 'E', "Action Raceing"),
                new Game("Fifa 22", 'E', "Sport"),
            };

            var shortGames = from game in games             // Selects short title games
                             where game.Title.Length < 9
                             select $"Game Title: {game.Title.ToUpper()}";

            foreach(var game in shortGames)
            {
                Console.WriteLine(game);
            }

            var mineCraft = games.Where(game => game.Title == "Minecraft")
                .Select(game => $"Title: {game.Title}, ESRB: {game.Esrb}, Genre: {game.Genre}");

            Console.WriteLine(mineCraft.FirstOrDefault());

            var tRated = from game in games
                         where game.Esrb == 'T'
                         select game.Title;

            Console.WriteLine("T Rated Games:");        // Selects T rated games
            foreach(var game in tRated)
            { 
                Console.WriteLine(game); 
            }

            var eRatedAction = from game in games
                               where game.Esrb == 'E' && game.Genre.Contains("Action")
                               select game.Title;

            Console.WriteLine("E Rated Action Games:");     // Selects E rated games
            foreach (var game in eRatedAction)
            {
                Console.WriteLine(game);
            }

        }
    }
}
