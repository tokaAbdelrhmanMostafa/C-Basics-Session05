using System.Drawing;

namespace C__Basics_Session05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            //Add a private string password = "secret"; field to a Book class. Try to print it from Main
            //  (outside the class). What happens, and why?

            //Book book = new Book();
            //Console.WriteLine(book.Password); //error
            #endregion
            #region Q2
            //Add an internal int copiesInStock = 5; field to Book. Print it from Main. Does it compile?
            //  Why ?
            //Book book = new Book();
            //Console.WriteLine(book.copiesInStock); //error private
            #endregion
            #region Q3
            ////Add a public string Title; field to Book. Set it and print it from Main
            //Book book = new Book();
            //book.Title = "C# Basics";
            //Console.WriteLine(book.Title);
            #endregion

            #region Q4
            //Declare an enum Genre { Fiction, NonFiction, Science }. Add a Genre property to Book,
            //assign it Genre.Science, and print it
            //Book book = new Book();
            //book.genre = Genre.Science;
            //Console.WriteLine(book.genre);
            #endregion

            #region Q5
            //Using the Genre enum above, print the underlying int value of
            //  Genre.Fiction, Genre.NonFiction, and Genre.Science by casting each to int.

            //int value = (int)Genre.Fiction;
            //Console.WriteLine(value);
            #endregion
            #region Q6
            //Given int genreNumber = 1;, cast it into a Genre value and print the result
            //int genreNumber = 1;
            //Genre g = (Genre)genreNumber;
            //Console.WriteLine(g);
            #endregion

            #region Q7
            //Given Genre genre = Genre.Fiction;, convert it into a string using ToString() and print it
            //Genre genre = Genre.Fiction;
            //Console.WriteLine(genre.ToString());
            #endregion

            #region q8
            //Given string genreText = "Science";, convert it into a Genre value using Enum.Parse() and
            //   print the result
            //string genreText = "Science";
            //bool r = Enum.TryParse(genreText, out Genre g);
            //Console.WriteLine(g);
            #endregion

            #region Q9
            //            Given string genreText = "Mystery"; (not a valid Genre value), use Enum.TryParse() to
            //attempt the conversion. Print ;
            //"Unknown genre" if it fails
            //string genreText = "Mystery";
            //bool r = Enum.TryParse(genreText, out Genre g);
            //Console.WriteLine(g);

            #endregion



        }
    }
}
