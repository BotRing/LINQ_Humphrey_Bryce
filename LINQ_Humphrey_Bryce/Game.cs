using System;
using System.Collections.Generic;
using System.Text;

namespace LINQ_Humphrey_Bryce
{
    class Game      // Assigns strings and chars
    {

        public string Title { get; }

        public char Esrb { get; }

        public string Genre {  get; }
        
        public Game(string titleParam, char esrbParam, string genreParam)
        {
            Title = titleParam;
            Esrb = esrbParam; 
            Genre = genreParam;
        }

    }
}
