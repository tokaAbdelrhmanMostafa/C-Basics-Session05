using System;
using System.Collections.Generic;
using System.Text;

namespace C__Basics_Session05
{
    public enum Genre
    {

        Fiction = 1, NonFiction, Science
    }

    internal class Book
    {
        private string password = "secret";
        int copiesInStock = 5;
        public Genre genre;

        public override string ToString()
        {
            return $"Book: {genre}";
        }
    }
}
